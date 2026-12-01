/*
 *  Copyright 2017 Nord Pool.
 *  This library is intended to aid integration with Nord Pool's Intraday API and comes without any warranty. Users of this library are responsible for separately testing and ensuring that it works according to their own standards.
 *  Please send feedback to idapi@nordpoolgroup.com.
 */

namespace Nordpool.ID.PublicApi.v1
{
	/// <summary>Market configuration for a market type. See documentation from: https://developers.nordpoolgroup.com/reference/configuration#market-types</summary>
	public class MarketConfiguration
	{
		/// <summary>Tick size</summary>
		public long TickSize { get; set; }

		/// <summary>Lot size</summary>
		public long LotSize { get; set; }
	}
}
