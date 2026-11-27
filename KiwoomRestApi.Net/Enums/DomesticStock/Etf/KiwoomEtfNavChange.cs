// free signals: https://194-242-56-10.sslip.io/m/gh
﻿namespace KiwoomRestApi.Net.Enums.DomesticStock.Etf
{
	/// <summary>
	/// NAV대비
	/// </summary>
	public enum KiwoomEtfNavChange
	{
		/// <summary>
		/// 전체
		/// </summary>
		All = 0,
		/// <summary>
		/// NAV > 전일종가
		/// </summary>
		NavGreaterThanPreviousDayClose = 1,
		/// <summary>
		/// 전일종가 > NAV
		/// </summary>
		NavLessThanPreviousDayClose = 2
	}
}
