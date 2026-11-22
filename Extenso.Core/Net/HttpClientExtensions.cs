namespace Extenso.Net;

/// <summary>
/// Provides extension methods for HTTP clients.
/// </summary>
public static class HttpClientExtensions
{
    extension(HttpClient httpClient)
    {
        /// <summary>
        /// Returns a data URL for the specified requestUri. This can be used to download and embed images, for example.
        /// </summary>
        /// <param name="requestUri">The URI of the resource to download.</param>
        /// <returns>A data URL. Example: <c>data:[media type];base64,data</c>.</returns>
        /// <remarks>
        /// The media type comes from the response content type. <see cref="HttpResponseMessage.EnsureSuccessStatusCode"/> throws when the response is not successful, and a response with no content type throws <see cref="NullReferenceException"/>.
        /// </remarks>
        public async Task<string> GetBase64DataUrlAsync(string requestUri)
        {
            using var response = await httpClient.GetAsync(requestUri);
            _ = response.EnsureSuccessStatusCode();
            byte[] bytes = await response.Content.ReadAsByteArrayAsync();
            string base64Data = Convert.ToBase64String(bytes);
            string contentType = response.Content.Headers.ContentType.MediaType;
            return $"data:{contentType};base64,{base64Data}";
        }
    }
}