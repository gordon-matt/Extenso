namespace Extenso.Collections;

/// <summary>
/// Provides a set of static methods for querying and manipulating objects of type <see cref="Queue{T}"/>.
/// </summary>
public static class QueueExtensions
{
    extension<T>(Queue<T> source)
    {
        /// <summary>
        /// Dequeues the specified number of objects from the beginning of the <see cref="Queue{T}"/>
        /// </summary>
        /// <param name="chunkSize">The number of objects to dequeue</param>
        /// <returns>The objects that are removed from the beginning of the <see cref="Queue{T}"/>.</returns>
        public IEnumerable<T> DequeueChunk(int chunkSize)
        {
            for (int i = 0; i < chunkSize && source.Count > 0; i++)
            {
                yield return source.Dequeue();
            }
        }
    }
}