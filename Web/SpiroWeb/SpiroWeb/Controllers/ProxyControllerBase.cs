using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SpiroWeb.Controllers
{
    [ValidateInput(false)]
    public abstract class ProxyControllerBase : Controller
    {
        // e.g. "http://localhost:7777/"
        protected abstract string TargetBaseUrl { get; }
        // local path prefix the proxy is routed on, e.g. "/Proxy/"
        protected abstract string ProxyPrefix { get; }

        private static readonly HttpClient httpClient = new HttpClient(new HttpClientHandler
        {
            AllowAutoRedirect = false,
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
            UseCookies = false
        })
        {
            Timeout = TimeSpan.FromMinutes(5)
        };

        // Headers that must not be forwarded in either direction
        private static readonly string[] excludedHeaders =
        {
            "Connection", "Keep-Alive", "Proxy-Authenticate", "Proxy-Authorization",
            "TE", "Trailer", "Transfer-Encoding", "Upgrade",
            "Host", "Accept-Encoding", "Content-Length", "Content-Encoding"
        };

        // {prefix}/{*path} -> {TargetBaseUrl}{path}?{query}
        public async Task<ActionResult> Index(string path)
        {
            // Relative urls in the proxied page (e.g. "api/dashboard", "styles.css") only resolve
            // under the proxy prefix when the browser url ends with a slash, so force it
            if (string.IsNullOrEmpty(path) && !Request.Url.AbsolutePath.EndsWith("/"))
            {
                return Redirect(Request.Url.AbsolutePath + "/" + Request.Url.Query);
            }

            var targetUrl = TargetBaseUrl + (path ?? string.Empty) + Request.Url.Query;

            using (var proxyRequest = new HttpRequestMessage(new HttpMethod(Request.HttpMethod), targetUrl))
            {
                if (Request.HttpMethod != "GET" && Request.HttpMethod != "HEAD")
                {
                    Request.InputStream.Position = 0;
                    proxyRequest.Content = new StreamContent(Request.InputStream);
                }

                foreach (string headerName in Request.Headers)
                {
                    if (excludedHeaders.Contains(headerName, StringComparer.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                    var headerValue = Request.Headers[headerName];
                    if (!proxyRequest.Headers.TryAddWithoutValidation(headerName, headerValue) && proxyRequest.Content != null)
                    {
                        proxyRequest.Content.Headers.TryAddWithoutValidation(headerName, headerValue);
                    }
                }

                using (var proxyResponse = await httpClient.SendAsync(proxyRequest, HttpCompletionOption.ResponseHeadersRead))
                {
                    Response.StatusCode = (int)proxyResponse.StatusCode;
                    Response.TrySkipIisCustomErrors = true;

                    var allHeaders = proxyResponse.Headers.Concat(
                        proxyResponse.Content != null
                            ? proxyResponse.Content.Headers.AsEnumerable()
                            : Enumerable.Empty<System.Collections.Generic.KeyValuePair<string, System.Collections.Generic.IEnumerable<string>>>());

                    foreach (var header in allHeaders)
                    {
                        if (excludedHeaders.Contains(header.Key, StringComparer.OrdinalIgnoreCase) ||
                            header.Key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }
                        foreach (var headerValue in header.Value)
                        {
                            Response.AppendHeader(header.Key,
                                header.Key.Equals("Location", StringComparison.OrdinalIgnoreCase)
                                    ? RewriteLocation(headerValue)
                                    : headerValue);
                        }
                    }

                    var mediaType = proxyResponse.Content?.Headers.ContentType?.MediaType ?? "application/octet-stream";

                    // The content type must be set by the ActionResult, not here: the global
                    // OutputCacheAttribute filter resets Response.ContentType to text/html
                    // after the action body runs (MVC OutputCachedPage.ProcessRequest side effect)
                    if (IsRewritableContent(mediaType))
                    {
                        // Rewrite root-relative urls so scripts, stylesheets and images
                        // referenced by the proxied page also load through this proxy
                        var body = await proxyResponse.Content.ReadAsStringAsync();
                        var bytes = Encoding.UTF8.GetBytes(RewriteRootRelativeUrls(body));
                        return File(bytes, mediaType + "; charset=utf-8");
                    }

                    var rawBytes = proxyResponse.Content != null
                        ? await proxyResponse.Content.ReadAsByteArrayAsync()
                        : new byte[0];
                    return File(rawBytes, proxyResponse.Content?.Headers.ContentType?.ToString() ?? mediaType);
                }
            }
        }

        private static bool IsRewritableContent(string mediaType)
        {
            return mediaType == "text/html" || mediaType == "text/css"
                || mediaType == "application/javascript" || mediaType == "text/javascript"
                || mediaType == "application/x-javascript";
        }

        // href="/x", src="/x", action="/x", url(/x) and fetch('/x') -> prefixed with the proxy prefix
        // (?!/) skips protocol-relative urls, (?!{prefix}/) skips already rewritten ones
        private string RewriteRootRelativeUrls(string body)
        {
            var skip = "(?!/|" + Regex.Escape(ProxyPrefix.Trim('/')) + "/)";
            body = Regex.Replace(body, @"(href|src|action)(\s*=\s*)([""'])/" + skip, "$1$2$3" + ProxyPrefix, RegexOptions.IgnoreCase);
            body = Regex.Replace(body, @"url\(\s*([""']?)/" + skip, "url($1" + ProxyPrefix, RegexOptions.IgnoreCase);
            // javascript api calls, both in .js files and inline <script> blocks
            body = Regex.Replace(body, @"\b(fetch\(\s*|new\s+EventSource\(\s*|new\s+WebSocket\(\s*)([""'`])/" + skip, "$1$2" + ProxyPrefix);
            return body;
        }

        private string RewriteLocation(string location)
        {
            if (location.StartsWith(TargetBaseUrl, StringComparison.OrdinalIgnoreCase))
            {
                return ProxyPrefix + location.Substring(TargetBaseUrl.Length);
            }
            if (location.StartsWith("/") && !location.StartsWith("//") &&
                !location.StartsWith(ProxyPrefix, StringComparison.OrdinalIgnoreCase))
            {
                return ProxyPrefix.TrimEnd('/') + location;
            }
            return location;
        }
    }
}
