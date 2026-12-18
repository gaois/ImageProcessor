namespace ImageProcessor.Web.Caching
{
    using System.Threading.Tasks;
    using System.Web;

    /// <summary>
    /// Optional asynchronous cache response interface.
    /// </summary>
    public interface IAsyncImageCache
    {
        /// <summary>
        /// Rewrites the path to point to the cached image.
        /// </summary>
        /// <param name="context">
        /// The <see cref="HttpContext"/> encapsulating all information about the request.
        /// </param>
        Task RewritePathAsync(HttpContext context);
    }
}