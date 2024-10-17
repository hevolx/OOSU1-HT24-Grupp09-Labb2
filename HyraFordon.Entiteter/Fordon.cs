using System.Net.NetworkInformation;
using System;

namespace HyraFordon.Entiteter
{
    public class Fordon
    {
        public int fordonId { get; set; }
        public string typ { get; set; }
        public int batteriNivå { get; set; }
        public string status { get; set; }
        public Station TillhörStation { get; set; }

        public Fordon(int fordonId, string typ, int batteriNivå, string status, Station tillhörStation)
        {
            this.fordonId = fordonId;
            this.typ = typ;
            this.batteriNivå = batteriNivå;
            this.status = status;
            TillhörStation = tillhörStation;
        }
        public override string ToString()
        {
            return $"{typ} (ID: {fordonId}, Batterinivå: {batteriNivå}, Status: {status}, Station: {TillhörStation.stationNamn})";
        }
    }
}
