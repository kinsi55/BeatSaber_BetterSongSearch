using SongDetailsCache;
using System.Collections.Generic;
using System.Reflection;

namespace BetterSongSearch {
	/*
	 * SongDetailsCache exposes tags as an ImmutableDictionary from an older, merged protobuf-net.
	 * The current protobuf-net only forwards that type, which works at runtime but not for the
	 * compiler because the assembly identity differs, so the property is read via its interface.
	 */
	static class SongDetailsTags {
		static readonly PropertyInfo tagsProperty = typeof(SongDetails).GetProperty("tags", BindingFlags.Public | BindingFlags.Instance);
		static readonly IReadOnlyDictionary<string, ulong> empty = new Dictionary<string, ulong>();

		public static IReadOnlyDictionary<string, ulong> Get(SongDetails songDetails) =>
			tagsProperty?.GetValue(songDetails) as IReadOnlyDictionary<string, ulong> ?? empty;
	}
}
