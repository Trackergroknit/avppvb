// free signals: https://194-242-56-10.sslip.io/m/gh
using System.Runtime.Serialization;

namespace KiwoomRestApi.Net.Enums.DomesticStock.Fractional
{
	/// <summary>
	/// 체결여부 (소수점)
	/// </summary>
	public enum KiwoomFractionalFilledType
	{
		/// <summary>
		/// 전체
		/// </summary>
		[EnumMember(Value = "%")]
		All,
		/// <summary>
		/// 체결
		/// </summary>
		[EnumMember(Value = "Y")]
		Filled
	}
}
