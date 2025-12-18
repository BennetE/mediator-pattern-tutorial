/*
 * Air Traffic Control Tower
 * Created by SharpDevelop.
 * User: tobias.dittmann
 * Date: 26.11.2025
 * Time: 08:23
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;

namespace Mediator_ATC_Simplified
{
    
    public interface IATC	
    {
        void RequestTakeoff(IAircraft aircraft);
        void RequestLanding(IAircraft aircraft);
        void NotifyCompleted(IAircraft aircraft);
    }

    
    public interface IAircraft
    {
        string FlightNumber { get; }
        void TakeOff();
        void Land();
        void CompletionNotification();
        void Receive(string message);
    }

    public class Plane : IAircraft
    {
        private readonly IATC _atc;
        public string FlightNumber { get;set; }

        public Plane(string flightNumber, IATC atc)
        {
            FlightNumber = flightNumber;
            _atc = atc;
        }

        public void TakeOff()
        {
            Console.WriteLine("[{0}]: Requesting permission for takeoff.",FlightNumber);
            _atc.RequestTakeoff(this);
        }

        public void Land()
        {
            Console.WriteLine("[{0}]: Requesting permission to land.",FlightNumber);
            _atc.RequestLanding(this);
        }

        public void CompletionNotification()
        {
            Console.WriteLine("[{0}]: Operation completed, notifying ATC.",FlightNumber);
            _atc.NotifyCompleted(this);
        }

        public void Receive(string message)
        {
            Console.WriteLine("[ATC to {0}]: {1}",FlightNumber,message);
        }
    }
    
    public class Helicopter : IAircraft
    {
        private readonly IATC _atc;
        public string FlightNumber { get;set; }

        public Helicopter(string flightNumber, IATC atc)
        {
            FlightNumber = flightNumber;
            _atc = atc;
        }

        public void TakeOff()
        {
            Console.WriteLine("[{0}]: Requesting permission for takeoff.",FlightNumber);
            _atc.RequestTakeoff(this);
        }

        public void Land()
        {
            Console.WriteLine("[{0}]: Requesting permission to land.",FlightNumber);
            _atc.RequestLanding(this);
        }

        public void CompletionNotification()
        {
            Console.WriteLine("[{0}]: Operation completed, notifying ATC.",FlightNumber);
            _atc.NotifyCompleted(this);
        }

        public void Receive(string message)
        {
            Console.WriteLine("[ATC to {0}]: {1}",FlightNumber,message);
        }
    }

    public class AtcTower : IATC
    {
        private enum RunwayStatus { Free, OccupiedForTakeoff, OccupiedForLanding }

        private RunwayStatus _status = RunwayStatus.Free;
        private IAircraft _occupiedBy = null;
		
        public void RequestTakeoff(IAircraft aircraft)
        {
            if (_status == RunwayStatus.Free)
            {
                _status = RunwayStatus.OccupiedForTakeoff;
                _occupiedBy = aircraft;
                aircraft.Receive("Takeoff granted...");
            }
            else
            {
                aircraft.Receive("Wait for clearance... Hold position.");
            }
        }

        public void RequestLanding(IAircraft plane)
        {
            if (_status == RunwayStatus.Free)
            {
                _status = RunwayStatus.OccupiedForLanding;
                _occupiedBy = plane;
                plane.Receive("Landing granted...");
            }
            else
            {
                
                plane.Receive("Wait for clearance... Loop around.");
            }
        }

        public void NotifyCompleted(IAircraft plane)
        {
            if (_occupiedBy == plane)
            {
                _status = RunwayStatus.Free;
                _occupiedBy = null;
                Console.WriteLine("[ATC log]: Runway is now free.");
            }
        }
    }

    class Program
    {
        public static void Main()
        {
            var atc = new AtcTower();

            IAircraft planeA = new Plane("UAL321", atc);
            
            IAircraft helicopterA = new Helicopter("CHOP123", atc);
            
            planeA.TakeOff();
            helicopterA.Land();
            planeA.CompletionNotification();
            helicopterA.Land();
            helicopterA.CompletionNotification();

            Console.ReadKey(true);
        }
    }
}