using Microsoft.AspNetCore.Components.Web.Virtualization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using static System.Net.WebRequestMethods;

namespace DDUP
{
	using Microsoft.AspNetCore.Components.Web;
	using System.Data.Common;
	using System.Text.Json;

	public sealed class PriceEntry
	{
		public int estimatedPrice { get; set; }
	}
	public class Ratings
	{
		public class RatingModeInfo
		{
			public string Name = "";
			public string Icon = "";
			public string UpgradePriority = "";
			public List<DDStat> RatingStatsPriority = new();
			public List<DDStat> SidesStatsPriority = new();
			public bool RequireResists = false;
			public string DPSMode = "Stats";
			public string APIRoles = "";
			public bool CanBeBestFor = false;
			public int ListIndex = -1;
			// Optional search/filter expression auto-applied when this mode is selected.
			public string SearchFilter = "";
			// Optional filter-chip selections auto-applied when this mode is selected.
			// null = leave the chip group untouched; empty list = clear it.
			public List<string>? FilterTypes = null;
			public List<string>? FilterSets = null;
			public List<string>? FilterOther = null;
		};
		
		private static Dictionary<string, RatingModeInfo>? RatingMap = null;
		private static void InitMap()
		{
			if (RatingMap == null)
				RatingMap = new Dictionary<string, RatingModeInfo>();
			
			int i = 0;
			foreach ( var v in RatingModes)
			{
				v.ListIndex = i++;
				RatingMap?.Add(v.Name, v);
			}
		}

		public static RatingModeInfo? GetRatingModeInfo( string ratingMode )
		{
			if (RatingMap == null)
				InitMap();
			if (RatingMap == null)
				return null;

			if (RatingMap.ContainsKey(ratingMode))
				return RatingMap[ratingMode];
			return null;
		}
		

		public static readonly List<RatingModeInfo> RatingModes = new()
		{			
			new RatingModeInfo
			{
				Name = "Builder App",
				Icon = "png/Apprentice_TinyIcon.png",
				UpgradePriority = "",
				RatingStatsPriority = new List<DDStat>() { DDStat.TowerDamage, DDStat.TowerRate, DDStat.TowerRange },
				SidesStatsPriority = new List<DDStat>() { DDStat.TowerHealth },
				RequireResists = false,
				DPSMode = "Stats",
				APIRoles = "app",
				CanBeBestFor = true
			},

			new RatingModeInfo
			{
				Name = "Builder Hermit",
				Icon = "png/Hermit_Icon_Tiny.png",
				UpgradePriority = "",
				RatingStatsPriority = new List<DDStat>() { DDStat.TowerDamage, DDStat.TowerRange, DDStat.TowerHealth },
				SidesStatsPriority = new List<DDStat>() { DDStat.TowerRate },
				RequireResists = false,
				DPSMode = "Stats",
				APIRoles = "hermit",
				CanBeBestFor = true
			},

			new RatingModeInfo
			{
				Name = "Builder TRange",
				Icon = "png/Tower Range.png",
				UpgradePriority = "",
				RatingStatsPriority = new List<DDStat>() { DDStat.TowerRange },
				SidesStatsPriority = new List<DDStat>() { DDStat.TowerHealth, DDStat.TowerDamage, DDStat.TowerRate },
				RequireResists = false,
				DPSMode = "Stats",
				APIRoles = "trange",
				CanBeBestFor = true
			},

			new RatingModeInfo
			{
				Name = "Builder EV",
				Icon = "png/Tower Damage.png",
				UpgradePriority = "",
				RatingStatsPriority = new List<DDStat>() { DDStat.TowerDamage },
				SidesStatsPriority = new List<DDStat>() { DDStat.TowerHealth, DDStat.TowerRate, DDStat.TowerRange },
				RequireResists = false,
				DPSMode = "Stats",
				APIRoles = "builder ev",
				CanBeBestFor = true
			},

			new RatingModeInfo
			{
				Name = "Builder Summoner",
				Icon = "png/Tower Health.png",
				UpgradePriority = "",
				RatingStatsPriority = new List<DDStat>() { DDStat.TowerHealth },
				SidesStatsPriority = new List<DDStat>() { DDStat.TowerDamage, DDStat.TowerRate, DDStat.TowerRange },
				RequireResists = false,
				DPSMode = "Stats",
				APIRoles = "summoner",
				CanBeBestFor = true
			},

			new RatingModeInfo
			{
				Name = "Builder Guardian",
				Icon = "png/Guardian_Tinyicon.png",
				UpgradePriority = "",
				RatingStatsPriority = new List<DDStat>() { DDStat.TowerHealth, DDStat.TowerRate, DDStat.TowerRange  },
				SidesStatsPriority = new List<DDStat>() { DDStat.TowerDamage },
				RequireResists = false,
				DPSMode = "Stats",
				APIRoles = "",
				CanBeBestFor = true
			},

			new RatingModeInfo
			{
				Name = "AB1 Only",
				Icon = "png/AB1/Monk AB1.png",
				UpgradePriority = "",
				RatingStatsPriority = new List<DDStat>() { DDStat.HeroAbility1 },
				SidesStatsPriority = new List<DDStat>() { DDStat.HeroHealth, DDStat.HeroDamage, DDStat.HeroCastRate },
				RequireResists = true,
				DPSMode = "Stats",
				APIRoles = "tb",
				CanBeBestFor = true
			},

			new RatingModeInfo
			{
				Name = "DPS AB1",
				Icon = "png/AB1/Countess AB1.png",
				UpgradePriority = "",
				RatingStatsPriority = new List<DDStat>() { DDStat.HeroDamage, DDStat.HeroAbility1 },
				SidesStatsPriority = new List<DDStat>() { DDStat.HeroHealth },
				RequireResists = true,
				DPSMode = "DPS",
				APIRoles = "dps ab1",
				CanBeBestFor = true
			},

			new RatingModeInfo
			{
				Name = "DPS AB2",
				Icon = "png/AB2/Hero Boost Monk AB2.png",
				UpgradePriority = "",
				RatingStatsPriority = new List<DDStat>() { DDStat.HeroDamage, DDStat.HeroAbility2 },
				SidesStatsPriority = new List<DDStat>() { DDStat.HeroHealth },
				RequireResists = true,
				DPSMode = "DPS",
				APIRoles = "dps ab2",
				CanBeBestFor = true
			},

			new RatingModeInfo
			{
				Name = "Hybrid DPS",
				Icon = "png/Hero Damage.png",
				UpgradePriority = "",
				RatingStatsPriority = new List<DDStat>() { DDStat.HeroDamage, DDStat.HeroAbility1, DDStat.HeroAbility2 },
				SidesStatsPriority = new List<DDStat>() { DDStat.HeroHealth },
				RequireResists = true,
				DPSMode = "DPS",
				APIRoles = "",
				CanBeBestFor = true
			},

			new RatingModeInfo
			{
				Name = "Pure DPS",
				Icon = "png/Hero Damage.png",
				UpgradePriority = "",
				RatingStatsPriority = new List<DDStat>() { DDStat.HeroDamage },
				SidesStatsPriority = new List<DDStat>() { DDStat.HeroHealth, DDStat.HeroAbility1, DDStat.HeroAbility2 },
				RequireResists = true,
				DPSMode = "DPS",
				APIRoles = "",
				CanBeBestFor = false
			},

			new RatingModeInfo
			{
				Name = "Gunwitch",
				Icon = "png/Gunwitch_TinyIcon.png",
				UpgradePriority = "",
				RatingStatsPriority = new List<DDStat>() { DDStat.HeroDamage, DDStat.TowerDamage, DDStat.TowerRate },
				SidesStatsPriority = new List<DDStat>() { DDStat.HeroHealth },
				RequireResists = true,
				DPSMode = "DPS",
				APIRoles = "gunwitch",
				CanBeBestFor = true
			},

			new RatingModeInfo
			{
				Name = "Needle Gunwitch",
				Icon = "png/Tower Range Gunwitch.png",
				UpgradePriority = "",
				RatingStatsPriority = new List<DDStat>() { DDStat.TowerRange },
				SidesStatsPriority = new List<DDStat>() { DDStat.HeroDamage, DDStat.TowerDamage, DDStat.TowerRate, DDStat.HeroHealth },
				RequireResists = true,
				DPSMode = "Stats",
				APIRoles = "",
				CanBeBestFor = false
			},

			new RatingModeInfo
			{
				Name = "Boost Summoner",
				Icon = "png/Summoner_TinyIcon.png",
				UpgradePriority = "",
				RatingStatsPriority = new List<DDStat>() { DDStat.HeroHealth },
				SidesStatsPriority = new List<DDStat>() { DDStat.HeroAbility2 },
				RequireResists = true,
				DPSMode = "Stats",
				APIRoles = "",
				CanBeBestFor = true
			},
		};



		static Dictionary<int, ItemViewRow> JsonQueries = [];
		static List<string> ValuableItemList = new();
		static int JsonQueryIndex = 0;

		static Dictionary<string, int[]> CV_Values = new() {
			["Builder App"]= new int[] { 2000, 25, 2050, 35, 2100, 50, 2150, 80, 2200, 150, 2250, 220, 2300, 500, 2350, 1000, 2400, 4000, 2450, 8000, 2500, 20000 }, // app builder
			["DPS AB2"]= new int[] { 1400, 20, 1450, 35, 1500, 50, 1550, 75, 1580, 150, 1600, 250, 1650, 500, 1700, 1000, 1750, 2000, 1800, 8000, 1850, 15000 }, // dps ab2
			["DPS AB1"]= new int[] { 1400, 20, 1500, 40, 1550, 60, 1600, 100, 1650, 300, 1700, 500, 1750, 1000, 1800, 2500  }, // dps ab1			
			["Builder TRange"] = new int[] { 1000, 5, 1050, 15, 1100, 30, 1150, 60, 1200, 150, 1250, 300, 1300, 750, 1350, 1500 }, //trange
			["Builder EV"] = new int[] { 1000, 5, 1050, 15, 1100, 30, 1150, 60, 1200, 150, 1250, 300, 1300, 750, 1350, 1500 }, // builder ev
			["Builder Summoner"]= new int[] { 1000, 5, 1050, 15, 1100, 30, 1150, 60, 1200, 150, 1250, 300, 1300, 750, 1350, 1500 }, // summoner
			["Builder Hermit"]= new int[] { 2000, 13, 2050, 17, 2100, 24, 2150, 40, 2200, 75, 2250, 110, 2300, 250, 2350, 500, 2400, 1000 }, // hermit
			["Hybrid DPS"] = new int[] { 1900, 20, 2000, 40, 2050, 60, 2150, 100, 2200, 200, 2250, 400, 2300, 700, 2350, 1200, 2400, 2000 }, // based off gunwitch
			["Gunwitch"] = new int[] { 1900, 20, 2000, 40, 2050, 60, 2150, 100, 2200, 200, 2250, 400, 2300, 700, 2350, 1200, 2400, 2000 }, // gunwitch
			["AB1 Only"] = new int[] { 1000, 20, 1050, 40, 1100, 100, 1150, 250, 1200, 1500, 1250, 3000 }, // ab1 only		
			["Builder Guardian"] = new int[] { 2000, 13, 2050, 17, 2100, 24, 2150, 40, 2200, 75, 2250, 110, 2300, 250, 2350, 500, 2400, 1000 }, // use hermit values for now
		};
		

		// how best to evaluate... ? 
		static Dictionary<string, float>[] BestRatings = new Dictionary<string, float>[RatingModes.Count];
		public static void ClearBestRatings()
		{
			ValuableItemList.Clear();
			JsonQueryIndex = 0;
			JsonQueries.Clear();

			for (int i = 0; i < RatingModes.Count; i++) { BestRatings[i] = new Dictionary<string, float>(); }
		}

		private static readonly HttpClient _http = new HttpClient();

		//public static async Task AsyncShiroPriceAPICall(DDUP.Pages.Index index)
		//{
		//	// skip this for now

		//	if (ValuableItemList.Count == 0)
		//		return;
		//	string json = JsonSerializer.Serialize(ValuableItemList);
		//	string encoded = Uri.EscapeDataString(json);

		//	var url = $"https://est.overflow.fun/estimate?mass={encoded}";
		//	Console.WriteLine("Sending " + url);

		//	// Force a timeout so "hang" becomes an error you can see
		//	using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

		//	try
		//	{
		//		using var req = new HttpRequestMessage(HttpMethod.Get, url);
		//		req.Headers.UserAgent.ParseAdd("DDGO/1.0"); // sometimes helps with picky servers

		//		using var resp = await _http.SendAsync(
		//			req,
		//			HttpCompletionOption.ResponseHeadersRead,
		//			cts.Token);

		//		Console.WriteLine($"Status: {(int)resp.StatusCode} {resp.ReasonPhrase}");

		//		var body = await resp.Content.ReadAsStringAsync(cts.Token);
		//		Console.WriteLine(body);
		//		var prices = JsonSerializer
		//			.Deserialize<List<PriceEntry>>(body)!
		//			.Select(x => x.estimatedPrice)
		//			.ToList();

		//		if (prices.Count == JsonQueries.Count)
		//		{
		//			for (int i = 0; i < prices.Count; i++)
		//			{
		//				Console.WriteLine(JsonQueries[i].Name + ": " + JsonQueries[i].Value + "=>" + prices[i]);
		//				// update price estimates
		//				JsonQueries[i].Value = prices[i];
		//				JsonQueries[i].UpdateValueDisplay();
		//			}
		//		}
		//		else
		//		{
		//			Console.WriteLine("Query Count Mismatch!");
		//		}
		
		//	}
		//	catch (TaskCanceledException ex)
		//	{
		//		Console.WriteLine("Timed out (or cancelled): " + ex.Message);
		//	}
		//	catch (HttpRequestException ex)
		//	{
		//		Console.WriteLine("HttpRequestException: " + ex.Message);
		//		if (ex.InnerException != null)
		//			Console.WriteLine("Inner: " + ex.InnerException.Message);
		//	}
		//	catch (Exception ex)
		//	{
		//		Console.WriteLine("Other exception: " + ex);
		//	}

		//	index.CalculateVanityTotals();
		//	index.SetPriceStatus("Armor prices live using Shiro's API", false);

		//}

		// Scores the row under every rating mode into CachedRatings/CachedSides.
		//
		// Split out of GetBestValue, which used to run this loop on every call and *append*
		// to the lists. The loader calls GetBestValue twice per item (once for CV, once for
		// the relative value), so every item paid for 28 EvalRatingAndUpgrades calls when
		// only the first 14 were ever read - the second pass indexes CachedRatings[i] for
		// i < RatingModes.Count and so always saw the first pass's numbers.
		//
		// Clearing first makes this idempotent; the old append could only ever grow.
		public static void ComputeRatings(ItemViewRow vr)
		{
			vr.CachedRatings.Clear();
			vr.CachedSides.Clear();

			for (int i = 0; i < Ratings.RatingModes.Count; i++)
			{
				(int rating, int sides) = EvalRatingAndUpgrades(vr, RatingModes[i].RatingStatsPriority, RatingModes[i].SidesStatsPriority, RatingModes[i].RequireResists, RatingModes[i].DPSMode == "DPS");
				vr.CachedRatings.Add(rating);
				vr.CachedSides.Add(sides);
			}
		}

		// Reads CachedRatings; call ComputeRatings first.
		// always measure CV first to also get the BestRatings populated
		public static (int, string) GetBestValue(bool measureCV, ItemViewRow vr)
		{
			string category = vr.Type;
			if (vr.IsArmor && !vr.IsEvent)
			{
				category = vr.Type + "_" + vr.Set;
			}

			if (measureCV)
			{
				int bestValue = 0;
				int bestIndex = 0;
				int bestIndexPriced = 0;
				int bestValuePriced = 0;
				for (int i = 0; i < RatingModes.Count; i++)
				{
					if (!RatingModes[i].CanBeBestFor)
						continue;
					bool isPriced = (RatingModes[i].APIRoles != "");

					int value = 0;
					if (isPriced)
					{
						if (CV_Values.ContainsKey(RatingModes[i].Name))
						{
							int rawValue = (int)(EvaluateExponential(vr.CachedRatings[i], CV_Values[RatingModes[i].Name]));

							value = rawValue;

							if (value > bestValue)
							{
								bestValue = value;
								bestIndex = i;
							}

							if ((value > bestValuePriced) && isPriced)
							{
								bestValuePriced = value;
								bestIndexPriced = i;
							}
						}
						else
						{
							Console.WriteLine("**ERROR**: Rating mode inconsistency");
						}
					}
					
					// best overall ratings per category
					if ((!BestRatings[i].ContainsKey(category)) || (vr.CachedRatings[i] > BestRatings[i][category]))
					{
						BestRatings[i][category] = vr.CachedRatings[i];
					}
				}

				if ((bestValuePriced > 0) && (vr.IsArmor) && (!vr.IsEvent))
				{
					ValuableItemList.Add(vr.CachedRatings[bestIndexPriced] + " " + RatingModes[bestIndexPriced].APIRoles);
					JsonQueries[JsonQueryIndex++] = vr;
				}

				// Detect missing sides and store a note for display
				if (bestValue != 0 && vr.IsArmor)
				{
					var bestMode = RatingModes[bestIndex];
					bool hasMissingSide = false;

					foreach (var stat in bestMode.SidesStatsPriority)
					{
						if (vr.Stats[(int)stat] <= 0)
						{
							hasMissingSide = true;
							break;
						}
					}

					vr.CvMissingSidesNote = hasMissingSide ? "Trading value may be lower due to missing sides" : "";
				}

				// return CV value
				if (bestValue != 0)
				{
					if (vr.IsArmor)
					{
						// round to nearest 5cv to not imply precision
						return ((int)((float)bestValue / 5.0f + 0.5f) * 5, RatingModes[bestIndex].Name);
					}
					return (0, "");
				}
				return (0, "");
			}
			else
			{
				// 2nd pass for substandard stuff only looks at Rating relative to top in category
				int bestValue = 0;
				int bestIndex = 0;
				for (int i = 0; i < RatingModes.Count; i++)
				{
					if (BestRatings[i].ContainsKey(category))
					{
						int value = (int)(vr.CachedRatings[i] * 1000 / BestRatings[i][category]);
						if (value > bestValue)
						{
							bestValue = value;
							bestIndex = i;
						}
					}
				}
				// return RelativeRatingIndex - goes negative for parsing in the front end later
				return (bestValue - 1000, RatingModes[bestIndex].Name);
			}
		}

		// exponential interoplation
		public static double EvaluateExponential(double x, int[] points)
		{
			int count = points.Length / 2;

			double minX = points[0];
			double maxX = points[points.Length - 2];
			double maxY = points[points.Length - 1];

			if (x < minX)
				return 0;

			if (x >= maxX)
				return maxY;

			// Find the segment [x0, x1] that contains x
			for (int i = 0; i < points.Length - 2; i += 2)
			{
				double x0 = points[i];
				double y0 = points[i + 1];
				double x1 = points[i + 2];
				double y1 = points[i + 3];

				if (x >= x0 && x <= x1)
				{
					if (y0 <= 0 || y1 <= 0)
						return y0;

					double t = (x - x0) / (x1 - x0);

					// Exponential interpolation via log-space
					double logY =
						Math.Log(y0) + t * (Math.Log(y1) - Math.Log(y0));

					return Math.Exp(logY);
				}
			}

			return maxY;
		}

		


		// ================= Custom weighted targets =================
		// A per-hero scoring target: a weight for each DDStat (1..10) plus hard requirements.
		// Weights generalise the preset RatingStatsPriority lists - an ordered priority list is
		// just descending weights - so scoring stays a linear function of the upgraded stats.
		// That matters: because every upgrade level adds exactly +1 to one stat and each stat has
		// the same cap (MaxStat), spending levels on the highest-weight unmaxed stat is provably
		// optimal for a linear objective, so the greedy allocation below is not a heuristic.
		public sealed class CustomTarget
		{
			public string Name = "";
			public double[] Weights = new double[11];

			// Per-item floor: an item that cannot reach this on its own fails and scores 0.
			public int[] Minimums = new int[11];

			// Per-character floor: the equipped set as a whole must reach this, hero base stats
			// included. Nothing to do with whether an individual item is any good - it exists for
			// stats like Hero Speed and Cast Rate that no build weights, but below which the hero
			// is unplayable. Enforced by Equip Best as a repair pass, not by the item scorer.
			public int[] CharacterMinimums = new int[11];

			public int MinResist = 0;

			// Score as if gear is only ever upgraded this far, rather than to its max level.
			// 0 keeps the original behaviour (spend the item's whole remaining level range).
			public int ExpectedLevel = 0;

			// A copy that spends the item's whole remaining level range whatever this target's
			// expected level is. For showing a piece's full ceiling rather than the budget the
			// scorer works to. Arrays are shared by reference: no evaluator mutates a target.
			public CustomTarget WithoutExpectedLevel() => ExpectedLevel == 0 ? this : new CustomTarget
			{
				Name = Name,
				Weights = Weights,
				Minimums = Minimums,
				CharacterMinimums = CharacterMinimums,
				MinResist = MinResist,
				ExpectedLevel = 0,
				Icon = Icon,
				EquipBestWeapons = EquipBestWeapons,
				EquipBestPets = EquipBestPets,
			};

			// Path to the icon shown beside this target in the hero dropdowns.
			public string Icon = "";

			// Whether Equip Best may choose the hero's weapon / pet for this target. Off by
			// default because neither is scored on its damage data, so the pick is only
			// meaningful once the grid has been filtered to the candidates you actually want -
			// which a builder target typically has no use for, and a DPS target always does.
			public bool EquipBestWeapons = false;
			public bool EquipBestPets = false;

			public bool HasAnyWeight()
			{
				for (int i = 1; i < 11; i++)
					if (Weights[i] > 0) return true;
				return false;
			}

			// Short label for the dropdown, e.g. "TDmg x2 > TRate".
			public string Summary() => FocusChipsHtml(FocusOf(null, this), ExpectedLevel);
		}

		// ===== Focus =====
		// The stats a rating mode actually cares about, best-weighted first. A custom target
		// exposes weights directly; a preset only has an ordered priority list, so every entry
		// weighs the same. Shared so the hero panel, the rating-mode dropdown tooltip and the
		// Auto Equip All report all describe a focus the same way.
		public sealed record FocusEntry(DDStat Stat, double Weight, bool Weighted);

		public static List<FocusEntry> FocusOf(RatingModeInfo? preset, CustomTarget? custom)
		{
			if (custom is not null)
				return Enumerable.Range(1, 10)
								 .Where(i => custom.Weights[i] > 0)
								 .OrderByDescending(i => custom.Weights[i])
								 .Select(i => new FocusEntry((DDStat)i, custom.Weights[i], true))
								 .ToList();

			if (preset is not null)
				return preset.RatingStatsPriority
							 .Distinct()
							 .Select(st => new FocusEntry(st, 1.0, false))
							 .ToList();

			return new List<FocusEntry>();
		}

		// The order an archetype pours upgrade levels into stats, independent of any one item.
		//
		// ItemViewRow.UpgradeOrder is the authoritative per-item answer, but it is filtered to
		// the stats that item happens to roll, so orders from different items cannot be merged
		// into a whole-loadout ranking. This reproduces the unfiltered sequence for callers that
		// rank across a whole hero.
		//
		// MUST mirror the two evaluators: EvalWeightedTarget spends minimums first and then by
		// descending weight, EvalRatingAndUpgrades walks rating stats and then sides. Change one
		// of those and this has to follow.
		public static List<DDStat> UpgradeOrderFor(RatingModeInfo? preset, CustomTarget? custom)
		{
			var order = new List<DDStat>();

			void Add(DDStat s)
			{
				if (!order.Contains(s)) order.Add(s);
			}

			if (custom is not null)
			{
				for (int i = 1; i < 11; i++)
					if (custom.Minimums[i] > 0) Add((DDStat)i);

				foreach (int i in Enumerable.Range(1, 10)
											.Where(i => custom.Weights[i] > 0)
											.OrderByDescending(i => custom.Weights[i]))
					Add((DDStat)i);

				return order;
			}

			if (preset is not null)
			{
				foreach (var s in preset.RatingStatsPriority) Add(s);
				foreach (var s in preset.SidesStatsPriority) Add(s);
			}

			return order;
		}

		// "x4", "x.5" - the leading zero is dropped so the chip stays narrow.
		public static string FormatWeight(double w)
		{
			string t = w.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
			if (t.StartsWith("0.")) t = t.Substring(1);
			return "x" + t;
		}

		// Stat icons are per hero template, so they follow whichever hero is on the panel.
		// Falls back to the Recruit set when no hero is selected yet.
		public static string StatIcon(string? heroTemplate, DDStat stat)
		{
			string key = (heroTemplate is not null && HeroTemplateData.Map.ContainsKey(heroTemplate))
				? heroTemplate
				: "DunDefPlayers.HeroTemplateRecruit";
			return HeroTemplateData.Map[key].StatIcons[(int)stat - 1];
		}

		// Focus rendered as HTML chips, for the places that can only take a string: the
		// rating-mode dropdown labels, whose "[...]" segment becomes a tooltip rendered as a
		// MarkupString. Icons rather than abbreviations - "TDmg x4" is four words of reading
		// where the tower-damage icon is instant, and the same icon already labels that stat
		// on the panel below.
		public static string FocusChipsHtml(IEnumerable<FocusEntry> focus, int expectedLevel, string? heroTemplate = null)
		{
			var chips = new List<string>();
			foreach (var f in focus.Take(4))
			{
				string mult = f.Weighted ? FormatWeight(f.Weight) : "";
				chips.Add($"<span class=\"tt-chip\"><img src=\"{StatIcon(heroTemplate, f.Stat)}\" alt=\"\" />{mult}</span>");
			}

			if (expectedLevel > 0)
				chips.Add($"<span class=\"tt-chip\"><img src=\"png/LevelUpIcon.png\" alt=\"\" />{expectedLevel}</span>");

			return chips.Count == 0 ? "no weights set" : string.Concat(chips);
		}

		public static string StatAbbreviation(DDStat s) => s switch
		{
			DDStat.TowerHealth => "THP",
			DDStat.TowerDamage => "TDmg",
			DDStat.TowerRange => "TRange",
			DDStat.TowerRate => "TRate",
			DDStat.HeroHealth => "HHP",
			DDStat.HeroDamage => "HDmg",
			DDStat.HeroSpeed => "HSpd",
			DDStat.HeroCastRate => "HRate",
			DDStat.HeroAbility1 => "Ab1",
			DDStat.HeroAbility2 => "Ab2",
			_ => s.ToString()
		};

		// Seed a custom target from a preset, so editing starts from something sensible:
		// primary stats descend 3,2,1..., secondary stats all get 0.5.
		public static CustomTarget FromPreset(RatingModeInfo info, string name)
		{
			var t = new CustomTarget { Name = name };
			double w = Math.Max(1.0, info.RatingStatsPriority.Count);
			foreach (var s in info.RatingStatsPriority)
			{
				t.Weights[(int)s] = w;
				w -= 1.0;
			}
			foreach (var s in info.SidesStatsPriority)
				if (t.Weights[(int)s] == 0) t.Weights[(int)s] = 0.5;

			return t;
		}

		// Returns (rating, sides). On a failed requirement the score is moved into `sides` and the
		// rating is zeroed, matching how EvalRatingAndUpgrades treats broken resists - the item
		// stays visible and sortable but never wins Equip Best.
		// Marks a custom target in the rating-mode dropdown labels.
		public const string CustomModePrefix = "★ ";

		// Resolves a formatted dropdown label to either a preset or a custom target.
		public static (RatingModeInfo? preset, CustomTarget? custom) ResolveMode(
			string? label, IEnumerable<CustomTarget> targets)
		{
			if (string.IsNullOrWhiteSpace(label))
				return (null, null);

			if (label.StartsWith(CustomModePrefix, StringComparison.Ordinal))
			{
				string rest = label.Substring(CustomModePrefix.Length);
				int close = rest.IndexOf(" (", StringComparison.Ordinal);
				string name = close > 0 ? rest.Substring(0, close) : rest;
				return (null, targets.FirstOrDefault(t => t.Name == name));
			}

			return (RatingModes.FirstOrDefault(v => label.StartsWith(v.Name, StringComparison.Ordinal)), null);
		}

		// Scores an item WITHOUT leaving the evaluator's working state on it.
		// Both evaluators write their simulated upgrades back into the row (UpgradedStats,
		// UpgradedResists, BrokenResists...) because the grid displays those. Panels scoring the
		// same shared rows against their own modes would therefore corrupt what the grid and the
		// other panels show, so snapshot and restore around the call.
		public static (int rating, int sides) EvalPreserving(
			ItemViewRow vr, RatingModeInfo? preset, CustomTarget? custom, bool dpsMode)
			=> EvalCore(vr, preset, custom, dpsMode, null);

		// Same contract, but also hands back the simulated post-upgrade stats the evaluator
		// produced before they were rolled back. Callers that want to know what an item looks
		// like once its levels are spent need this: reading vr.UpgradedStats afterwards would
		// only ever show the grid's own simulation.
		public static (int rating, int sides) EvalPreserving(
			ItemViewRow vr, RatingModeInfo? preset, CustomTarget? custom, bool dpsMode, out int[] upgradedStats)
		{
			var projection = new UpgradeProjection();
			var result = EvalCore(vr, preset, custom, dpsMode, projection);
			upgradedStats = projection.Stats;
			return result;
		}

		// Everything an evaluator simulated on its way to a score, captured before it was rolled
		// back off the row. Stats are 1 level per point; resists are not - they are bought as a
		// block to reach the target, which is what ResistUpgrades cost. WeaponLevels are the
		// levels handed to weapon/pet stats, which no evaluator projects per stat.
		public sealed class UpgradeProjection
		{
			public int[] Stats = new int[11];
			public int[] Resists = new int[4];
			public int ResistUpgrades;   // -1 = the resist requirement cannot be met at all
			public int WeaponLevels;

			// The order the evaluator fills stats in: Order[0] is upgraded to its cap first.
			// A stat can be listed here having received nothing, when the levels ran out or it
			// was already at its cap - the rank is the archetype's intent, not the receipt.
			public List<DDStat> Order = new();

			public void CaptureFrom(ItemViewRow vr)
			{
				Stats = (int[])vr.UpgradedStats.Clone();
				Resists = (int[])vr.UpgradedResists.Clone();
				ResistUpgrades = vr.UpgradesRequiredForResists;
				WeaponLevels = vr.UpgradesLeftForWeaponStats;
				Order = new List<DDStat>(vr.UpgradeOrder);
			}
		}

		public static (int rating, int sides) EvalProjecting(
			ItemViewRow vr, RatingModeInfo? preset, CustomTarget? custom, bool dpsMode,
			out UpgradeProjection projection)
		{
			projection = new UpgradeProjection();
			return EvalCore(vr, preset, custom, dpsMode, projection);
		}

		// capture == null skips building a projection entirely. This runs per item per panel -
		// Auto Equip All alone scores every loadout repeatedly - so the clones stay off the
		// path of callers that only want the score.
		private static (int rating, int sides) EvalCore(
			ItemViewRow vr, RatingModeInfo? preset, CustomTarget? custom, bool dpsMode,
			UpgradeProjection? capture)
		{
			if (preset is null && custom is null)
			{
				capture?.CaptureFrom(vr);
				return (vr.Rating, vr.Sides);
			}

			var savedStats = (int[])vr.UpgradedStats.Clone();
			var savedResists = (int[])vr.UpgradedResists.Clone();
			var savedOrder = new List<DDStat>(vr.UpgradeOrder);
			bool savedBroken = vr.BrokenResists;
			bool savedFails = vr.FailsRequirements;
			int savedResistUpgrades = vr.UpgradesRequiredForResists;
			int savedWeaponLevels = vr.UpgradesLeftForWeaponStats;

			try
			{
				return custom is not null
					? EvalWeightedTarget(vr, custom, dpsMode)
					: EvalRatingAndUpgrades(vr, preset!.RatingStatsPriority, preset.SidesStatsPriority,
											preset.RequireResists, dpsMode);
			}
			finally
			{
				capture?.CaptureFrom(vr);

				vr.UpgradeOrder.Clear();
				vr.UpgradeOrder.AddRange(savedOrder);
				Array.Copy(savedStats, vr.UpgradedStats, savedStats.Length);
				Array.Copy(savedResists, vr.UpgradedResists, savedResists.Length);
				vr.BrokenResists = savedBroken;
				vr.FailsRequirements = savedFails;
				vr.UpgradesRequiredForResists = savedResistUpgrades;
				vr.UpgradesLeftForWeaponStats = savedWeaponLevels;
			}
		}

		public static (int, int) EvalWeightedTarget(ItemViewRow vr, CustomTarget t, bool bUpgradeWeaponStats)
		{
			// Budget upgrades against the level the user actually expects to reach, not the
			// item's ceiling. Items already at or past it get nothing more to spend.
			int effectiveMaxLevel = (t.ExpectedLevel > 0)
				? Math.Min(vr.MaxLevel, t.ExpectedLevel)
				: vr.MaxLevel;

			int levelsLeft = Math.Max(0, effectiveMaxLevel - vr.Level);

			for (int i = 0; i < 4; i++)
				vr.UpgradedResists[i] = vr.Resists[i];
			for (int i = 1; i < 11; i++)
				vr.UpgradedStats[i] = vr.Stats[i];

			vr.UpgradesRequiredForResists = 0;
			vr.BrokenResists = false;
			vr.FailsRequirements = false;
			vr.UpgradeOrder.Clear();

			// ---- requirement: minimum resistance (armour only) ----
			if (t.MinResist > 0 && vr.IsArmor)
			{
				bool quadResists = vr.Resists[0] != 0 && vr.Resists[1] != 0
								&& vr.Resists[2] != 0 && vr.Resists[3] != 0;

				int target = Math.Min(t.MinResist, vr.ResistanceTarget);
				int required = GetUpgradesRequired(target, vr.Resists[0], vr.Resists[1], vr.Resists[2], vr.Resists[3]);

				int overcappedUpgradesLeft = effectiveMaxLevel / 10 - vr.Level / 10;
				int overcappedUpgradesNeeded =
					Math.Max(0, target - ((vr.Resists[0] < 23) ? 23 : vr.Resists[0])) +
					Math.Max(0, target - ((vr.Resists[1] < 23) ? 23 : vr.Resists[1])) +
					Math.Max(0, target - ((vr.Resists[2] < 23) ? 23 : vr.Resists[2])) +
					Math.Max(0, target - ((vr.Resists[3] < 23) ? 23 : vr.Resists[3]));

				if (quadResists && overcappedUpgradesLeft >= overcappedUpgradesNeeded && levelsLeft >= required)
				{
					levelsLeft -= required;
					for (int i = 0; i < 4; i++)
						vr.UpgradedResists[i] = Math.Max(vr.UpgradedResists[i], target);
					vr.UpgradesRequiredForResists = required;
				}
				else
				{
					vr.UpgradesRequiredForResists = -1;
					vr.BrokenResists = true;
					vr.FailsRequirements = true;
				}
			}

			if (bUpgradeWeaponStats && ((vr.Type == "Weapon") || (vr.Type == "Pet")))
			{
				vr.UpgradesLeftForWeaponStats = levelsLeft;
				levelsLeft = 0;
			}
			else
				vr.UpgradesLeftForWeaponStats = 0;

			// ---- phase 1: buy the minimums first, whatever they cost ----
			// Done before the weighted spend because a requirement is not negotiable: a low-weight
			// stat with a minimum still has to reach it before anything else gets upgraded.
			for (int i = 1; i < 11; i++)
			{
				int min = t.Minimums[i];
				if (min <= 0) continue;

				// A stat the item does not roll at all can never be upgraded onto it.
				if (vr.Stats[i] == 0) { vr.FailsRequirements = true; continue; }

				// Ahead of the weighted stats in the order because a minimum is not negotiable.
				vr.UpgradeOrder.Add((DDStat)i);

				int deficit = min - vr.UpgradedStats[i];
				if (deficit > 0)
				{
					int room = vr.MaxStat - vr.UpgradedStats[i];
					int invest = Math.Max(0, Math.Min(Math.Min(deficit, room), levelsLeft));
					vr.UpgradedStats[i] += invest;
					levelsLeft -= invest;
				}

				if (vr.UpgradedStats[i] < min)
					vr.FailsRequirements = true;
			}

			// ---- phase 2: spend what is left, highest weight first ----
			foreach (int i in Enumerable.Range(1, 10)
										.Where(i => t.Weights[i] > 0 && vr.Stats[i] != 0)
										.OrderByDescending(i => t.Weights[i]))
			{
				if (!vr.UpgradeOrder.Contains((DDStat)i)) vr.UpgradeOrder.Add((DDStat)i);
				int room = vr.MaxStat - vr.UpgradedStats[i];
				int invest = Math.Max(0, Math.Min(room, levelsLeft));
				vr.UpgradedStats[i] += invest;
				levelsLeft -= invest;
			}

			double score = 0;
			for (int i = 1; i < 11; i++)
			{
				if (t.Weights[i] <= 0 || vr.Stats[i] == 0) continue;
				score += t.Weights[i] * Math.Ceiling((double)vr.UpgradedStats[i] * vr.SetBonus);
			}

			int rating = (int)Math.Round(score);

			// Requirements unmet: keep the number visible as "sides" but score it out of contention.
			if (vr.FailsRequirements)
				return (0, rating);

			return (rating, 0);
		}

		public static (int, int) EvalRatingAndUpgrades(ItemViewRow vr, List<DDStat> RatingStatsPriority, List<DDStat> SidesStatsPriority, bool bRequireResists, bool bUpgradeWeaponStats)
		{
			int rating = 0;
			int sides = 0;
			
			// first we figure out resistances			
			int levelsLeft = vr.MaxLevel - vr.Level;
			bool bMaxedResists = !vr.IsArmor;
			
			for (int i = 0; i < 4; i++)
				vr.UpgradedResists[i] = vr.Resists[i];
			bool quadResists = vr.Resists[0] != 0 && vr.Resists[1] != 0 && vr.Resists[2] != 0 && vr.Resists[3] != 0;

			vr.UpgradesRequiredForResists = 0;
			vr.BrokenResists = false;

			if (vr.IsArmor)
			{				
				int upgradesRequiredForResists = GetUpgradesRequired(vr.ResistanceTarget, vr.Resists[0], vr.Resists[1], vr.Resists[2], vr.Resists[3]);
				int overcappedUpgradesLeft = vr.MaxLevel / 10 - vr.Level / 10;
				int overcappedUpgradesNeeded =
					Math.Max(0, (vr.ResistanceTarget - ((vr.Resists[0] < 23) ? 23 : vr.Resists[0]))) +
					Math.Max(0, (vr.ResistanceTarget - ((vr.Resists[1] < 23) ? 23 : vr.Resists[1]))) +
					Math.Max(0, (vr.ResistanceTarget - ((vr.Resists[2] < 23) ? 23 : vr.Resists[2]))) +
					Math.Max(0, (vr.ResistanceTarget - ((vr.Resists[3] < 23) ? 23 : vr.Resists[3])));

				if ((overcappedUpgradesLeft >= overcappedUpgradesNeeded) && (levelsLeft >= upgradesRequiredForResists))
				{
					if (bRequireResists && quadResists)
					{
						levelsLeft -= upgradesRequiredForResists;
						vr.UpgradedResists[0] = Math.Max(vr.UpgradedResists[0], vr.ResistanceTarget);
						vr.UpgradedResists[1] = Math.Max(vr.UpgradedResists[1], vr.ResistanceTarget);
						vr.UpgradedResists[2] = Math.Max(vr.UpgradedResists[2], vr.ResistanceTarget);
						vr.UpgradedResists[3] = Math.Max(vr.UpgradedResists[3], vr.ResistanceTarget);
						bMaxedResists = true;
					}
					vr.UpgradesRequiredForResists = upgradesRequiredForResists;										
				}
				else
					vr.UpgradesRequiredForResists = -1;
			}

			for (int i = 1; i < 11; i++)
				vr.UpgradedStats[i] = vr.Stats[i];

			if ((bUpgradeWeaponStats) && ((vr.Type == "Weapon") || (vr.Type == "Pet")))
			{
				vr.UpgradesLeftForWeaponStats = levelsLeft;
				levelsLeft = 0;
			}
			else
				vr.UpgradesLeftForWeaponStats = 0;


			vr.UpgradeOrder.Clear();

			foreach (var v in RatingStatsPriority)
			{
				if (vr.Stats[(int)v] == 0) continue;// skip missing stats
				vr.UpgradeOrder.Add(v);
				int levelToMax = vr.MaxStat - vr.Stats[(int)v];
				int levelsToInvest = Math.Max(0, Math.Min(levelToMax, levelsLeft));
				vr.UpgradedStats[(int)v] += levelsToInvest;
				levelsLeft -= levelsToInvest;
				rating += (int)Math.Ceiling((double)vr.UpgradedStats[(int)v] * vr.SetBonus);
			}

			foreach (var v in SidesStatsPriority)
			{
				if (vr.Stats[(int)v] == 0) continue; // skip missing stats
				if (!vr.UpgradeOrder.Contains(v)) vr.UpgradeOrder.Add(v);
				int levelToMax = vr.MaxStat - vr.Stats[(int)v];
				int levelsToInvest = Math.Max(0, Math.Min(levelToMax, levelsLeft));
				vr.UpgradedStats[(int)v] += levelsToInvest;
				levelsLeft -= levelsToInvest;
				sides += (int)Math.Ceiling((double)vr.UpgradedStats[(int)v] * vr.SetBonus);
			}

			if (bRequireResists && !bMaxedResists && (vr.Resists[0] + vr.Resists[1] + vr.Resists[2] + vr.Resists[3] < vr.ResistanceTarget * 4))
			{
				sides += rating;
				rating = 0;
				vr.BrokenResists = true;
			}
					
			// actual rating and sides can be higher because each stat gets ceilinged first, but we wont' worry about that.
			return (rating, sides);
		}

		static int[] ResistRequirements =
	{
			42,42,42,41,41,41,40,40,40,              // -29 to -21
            39, 39, 38, 38, 37, 37, 36, 36, 35, 34,  // -20 to -11
			33, 32, 31, 30, 29, 28, 27, 26, 25, 24,  // -10 to -1
			23, 23, 22, 21, 20, 19, 18, 17, 16, 15,  // 0 to 9
			14, 13, 12, 11, 10, 9, 9, 8, 8, 7, // 10 to 19
			7, 6, 5, 6, 5, 4, 3, 2, 1, 0, -1, -2}; // 20 to 31

		// Hero level needed to equip each gated quality tier. Names must match the quality
		// strings produced by the save parser (DDDatabase's qualityList) exactly - "Mythic"
		// was previously written as "Mythical" here, so that tier was never actually gated.
		public static readonly (string Quality, int MinHeroLevel)[] QualityLevelGates =
		{
			("Godly", 60), ("Mythic", 74), ("Trans", 78), ("Supreme", 83),
			("Ult90", 90), ("Ult93", 93), ("Ult+", 100), ("Ult++", 100)
		};

		public static bool IsQualityAllowedForLevel(string quality, int heroLevel)
		{
			foreach (var gate in QualityLevelGates)
				if (string.Equals(quality, gate.Quality, StringComparison.OrdinalIgnoreCase))
					return heroLevel >= gate.MinHeroLevel;

			return true; // ungated tier
		}

		public static List<string> ExcludedQualitiesForLevel(int heroLevel) =>
			QualityLevelGates.Where(g => heroLevel < g.MinHeroLevel)
							 .Select(g => g.Quality)
							 .ToList();

		public static int GetUpgradesRequired(int tgt, int g, int p, int f, int l)
		{
			int delta = tgt - 29;

			int greq = ((g >= -29) && (g < 31)) ? ResistRequirements[g + 29] + delta : 0;
			int preq = ((p >= -29) && (p < 31)) ? ResistRequirements[p + 29] + delta : 0;
			int freq = ((f >= -29) && (f < 31)) ? ResistRequirements[f + 29] + delta : 0;
			int lreq = ((l >= -29) && (l < 31)) ? ResistRequirements[l + 29] + delta : 0;

			if (greq < 0) greq = 0;
			if (preq < 0) preq = 0;
			if (freq < 0) freq = 0;
			if (lreq < 0) lreq = 0;

			return greq + preq + freq + lreq;
		}
	}
}
