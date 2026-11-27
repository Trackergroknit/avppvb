// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using System.Runtime.Serialization;

namespace KiwoomRestApi.Net.Enums.UsStock.Chart
{
	/// <summary>
	/// 거래소구분
	/// </summary>
	public enum KiwoomUsStockChartExchangeType
	{
		/// <summary>
		/// NA : AMEX
		/// </summary>
		[EnumMember(Value = "NA")]
		Amex,
		/// <summary>
		/// ND : NASDAQ
		/// </summary>
		[EnumMember(Value = "ND")]
		Nasdaq,
		/// <summary>
		/// NY : NYSE
		/// </summary>
		[EnumMember(Value = "NY")]
		Nyse
	}
}
