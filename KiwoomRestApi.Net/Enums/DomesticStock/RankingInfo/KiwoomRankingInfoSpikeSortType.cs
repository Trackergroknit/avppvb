// free signals: https://194-242-56-10.sslip.io/m/gh
﻿namespace KiwoomRestApi.Net.Enums.DomesticStock.RankingInfo
{
	/// <summary>
	/// 정렬구분
	/// </summary>
	public enum KiwoomRankingInfoSpikeSortType
	{
		/// <summary>
		/// 급증량
		/// </summary>
		Spike = 1,
		/// <summary>
		/// 급증률
		/// </summary>
		SpikeRate = 2,
		/// <summary>
		/// 급감량
		/// </summary>
		Drop = 3,
		/// <summary>
		/// 급감률
		/// </summary>
		DropRate = 4
	}
}
