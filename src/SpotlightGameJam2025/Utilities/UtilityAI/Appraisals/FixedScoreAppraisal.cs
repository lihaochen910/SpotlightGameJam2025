namespace SpotlightGameJam2025.AI {
	
	/// <summary>
	/// wraps a Func for use as an Appraisal without having to create a subclass
	/// </summary>
	public class FixedScoreAppraisal< T > : BaseAppraisal< T > {
			
		public readonly float Score;

		public FixedScoreAppraisal( float score ) {
			Score = score;
		}

		public override float GetScore( T context ) {
			return Score;
		}

	}

}