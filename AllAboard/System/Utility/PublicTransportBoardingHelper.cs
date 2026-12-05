using Game.Creatures;
using Game.Vehicles;
using Unity.Burst;
using Unity.Entities;

namespace AllAboard.System.Utility
{
    public class PublicTransportBoardingHelper
    {
        public enum TransportFamily
        {
            Train,
            Bus
        }

        public static readonly SharedStatic<uint> TrainMaxAllowedMinutesLate =
            SharedStatic<uint>.GetOrCreate<PublicTransportBoardingHelper, TrainMaxAllowedMinutesLateKey>();

        public static readonly SharedStatic<uint> BusMaxAllowedMinutesLate =
            SharedStatic<uint>.GetOrCreate<PublicTransportBoardingHelper, BusMaxAllowedMinutesLateKey>();


        /*
         * https://docs.unity3d.com/Packages/com.unity.burst@1.7/manual/docs/AdvancedUsages.html#shared-static
         * don't forget your static initializers kids, or SharedStatic<bool> will just have undefined behavior
         */
        static PublicTransportBoardingHelper()
        {
            TrainMaxAllowedMinutesLate.Data = 0;
            BusMaxAllowedMinutesLate.Data = 0;
        }

        public static bool ArePassengersReady(DynamicBuffer<Passenger> passengers,
            ComponentLookup<CurrentVehicle> currentVehicleData,
            PublicTransport publicTransport,
            TransportFamily transportFamily,
            uint simulationFrameIndex)
        {
            uint maxAllowedMinutesLate;
            switch (transportFamily)
            {
                case TransportFamily.Bus:
                    maxAllowedMinutesLate = BusMaxAllowedMinutesLate.Data;
                    break;
                case TransportFamily.Train:
                default:
                    maxAllowedMinutesLate = TrainMaxAllowedMinutesLate.Data;
                    break;
            }

            return BoardingDeadline.IsExceeded(simulationFrameIndex, publicTransport.m_DepartureFrame, maxAllowedMinutesLate)
                || AreAllPassengersBoarded(passengers, currentVehicleData);
        }

        private static bool AreAllPassengersBoarded(DynamicBuffer<Passenger> passengers,
            ComponentLookup<CurrentVehicle> currentVehicleData)
        {
            for (var index = 0; index < passengers.Length; ++index)
            {
                var passenger2 = passengers[index].m_Passenger;
                if (currentVehicleData.TryGetComponent(passenger2, out var vehicle) &&
                    (vehicle.m_Flags & CreatureVehicleFlags.Ready) == 0)
                    return false;
            }

            return true;
        }

        //these private classes are absolute unity wizardry for having multiple SharedStatic in one class.
        private class TrainMaxAllowedMinutesLateKey
        {
        }

        private class BusMaxAllowedMinutesLateKey
        {
        }

        private class CleanUpPathfindingQueueKey
        {
        }
    }
}
