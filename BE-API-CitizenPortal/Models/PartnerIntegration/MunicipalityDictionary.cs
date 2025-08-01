using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BE_API_CitizenPortal.Models.MunicipalityDictionary
{
	public static class MunicipalityDictionary
	{
		private static readonly Dictionary<string, string> KeyValues = new Dictionary<string, string>
	{
		{ "George Municipality", "EMS_George" },
		{ "Greater Tzaneen Municipality", "EMS_GreaterTzaneen" },
		{ "Joe Gqabi Municipality", "EMS_JoeGqabi" },
		{ "Joe Morolong Municipality", "EMS_JoeMorolong" },
		{ "Kai Garib Municipality", "EMS_kaigarib" },
		{ "KarooHoogland Municipality", "EMS_KarooHoogland" },
		{ "Mnquma Municipality", "EMS_Mnquma" },
		{ "Thembelihle Municipality", "EMS_Thembelihle" },
		{ "Tsantsabane Municipality", "EMS_Tsantsabane" }
	};

		public static string GetMunicipalityValue(string keyName)
		{
			return KeyValues.TryGetValue(keyName, out var value) ? value : null;
		}
	}
}
