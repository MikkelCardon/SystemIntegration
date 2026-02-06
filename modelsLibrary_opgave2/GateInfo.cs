namespace GateInfo;

public class GateInfo
{
    public int GateNumber { get; set; }
    public string FlightNumber { get; set; }

    public GateInfo() {}
    
    public GateInfo(int gateNumber, Airline airline)
    {
        GateNumber  = gateNumber;
        FlightNumber = airline.ToString() + Random.Shared.Next(1000, 2000);
    }

    public override string ToString()
    {
        return $"GateInfo: {GateNumber} - {FlightNumber}";
    }
}
