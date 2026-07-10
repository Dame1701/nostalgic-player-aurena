/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;

namespace Polycode.NostalgicPlayer.Kit.Interfaces
{
	/// <summary>
	/// Implemented by players that can fast-forward by advancing their emulation
	/// without producing audio. For emulated formats with no random access (e.g.
	/// SID) a seek must run the machine forward to the target; doing so silently
	/// is far cheaper than rendering and discarding the audio along the way.
	/// </summary>
	public interface ISilentSeek
	{
		/// <summary>
		/// Advance the player to the given position from where its emulation
		/// currently sits, producing no audio. The caller is responsible for
		/// resetting to the song start first when seeking backwards.
		/// </summary>
		void SeekSilent(TimeSpan position);
	}
}
