using System;
using System.Collections.Generic;
using System.Linq;

namespace Desynchronized.TNDBS.Extenders;

public static class NewsSelector
{
    /// <param name="tracker"></param>
    extension(Pawn_NewsKnowledgeTracker tracker)
    {
        /// <summary>
        ///     Selects all news of this pawn that this pawn remembers. Returns a List[TaleNewsReference].
        ///     <para />
        ///     Performance advisory: This should be slightly faster than the TaleNews variant.
        /// </summary>
        /// <returns></returns>
        [Obsolete("Try to leave HugsLib")]
        public IEnumerable<TaleNewsReference> GetAllValidNonForgottenNewsReferences()
        {
            if (tracker == null)
            {
                return [];
            }

            // EMBRACE THE POWER OF LINQ; LINQ PROTECTS
            return new List<TaleNewsReference>(tracker.AllValidNewsReferences).FindAll(reference =>
                !reference.NewsIsLocallyForgotten);
        }

        /// <summary>
        ///     Selects all news that this pawn remembers. Returns a List[TaleNews].
        ///     <para />
        ///     Performance advisory: This should be slightly slower than the TaleNewsReference variant.
        /// </summary>
        /// <returns></returns>
        [Obsolete("Try to leave HugsLib")]
        public IEnumerable<TaleNews> GetAllValidNonForgottenNews()
        {
            return tracker == null
                ? []
                :
                // EMBRACE THE POWER OF LINQ; LINQ PROTECTS
                tracker.GetAllValidNonForgottenNewsReferences().Select(reference => reference.ReferencedTaleNews);
        }

        /// <summary>
        ///     Selects all news that this pawn has forgotten. Returns a List[TaleNewsReference].
        /// </summary>
        /// <returns></returns>
        public IEnumerable<TaleNewsReference> GetAllForgottenNewsReferences()
        {
            return tracker?.AllNewsReferences_ReadOnlyList.FindAll(reference => reference.NewsIsLocallyForgotten) ??
                   Enumerable.Empty<TaleNewsReference>();
        }
    }

    /// <summary>
    ///     Selects all news that are remembered by at least one pawn. Returns a List[TaleNews].
    /// </summary>
    /// <param name="database"></param>
    /// <returns></returns>
    [Obsolete("Try to leave HugsLib")]
    public static IEnumerable<TaleNews> GetAllValidNonPermForgottenNews(this TaleNewsDatabase database)
    {
        return database?.ListOfAllTaleNews.FindAll(news => news.IsValid() && !news.PermanentlyForgotten) ??
               Enumerable.Empty<TaleNews>();
    }
}