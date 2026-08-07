using Microsoft.VisualStudio.TestTools.UnitTesting;
using Polycode.NostalgicPlayer.Ports.LibSidPlayFp;

namespace Polycode.NostalgicPlayer.Ports.Tests.LibSidPlayFp.Test
{
	/// <summary>
	/// A single Player.Play can hand the mixer a sample count larger than the chip's fixed (20 ms) buffer
	/// when an accumulated cycle delta produces a burst of samples. DoMix must not index past the buffers
	/// it was given — an unchecked write there terminated the whole app (Aurena crash, 2026-08-07,
	/// IndexOutOfRangeException in SimpleMixer.DoMix while playing Ninja.sid).
	/// </summary>
	[TestClass]
	public class TestSimpleMixer
	{
		[TestMethod]
		public void DoMix_WithMoreSamplesThanTheBuffersHold_DoesNotOverrun()
		{
			// One chip, stereo: DoMix writes two output values per sample.
			short[] chip = new short[4];
			short[] output = new short[8];

			SimpleMixer mixer = new SimpleMixer(true, [chip], 1);

			// Ask for more samples than either the chip buffer (4) or the output (8 / 2 = 4) can supply.
			uint written = mixer.DoMix(output, 16);

			// It must clamp to what the buffers can safely hold rather than reading/writing out of bounds.
			Assert.IsTrue(written <= (uint)output.Length, "DoMix wrote past the output buffer");
		}
	}
}
