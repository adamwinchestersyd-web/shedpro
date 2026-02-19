using Resolv.Extensions.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF
{
    /// <summary>
    /// Represents the relative position of a change, so that outside code can compare events with the 
    /// </summary>
    public struct CMFSerial
    {
        /// <summary>
        /// Returns a CMFSerial initialised with the current time as a base
        /// </summary>
        /// <returns></returns>
        public static CMFSerial NewSerial
        {
            get
            {
                return new CMFSerial(DateTime.UtcNow, 0);
            }
        }


        DateTime _baseTime;
        int _serial;

        public CMFSerial(DateTime baseTime, int serial)
        {
            _baseTime = baseTime;
            _serial = serial;
        }


        public DateTime BaseTime
        {
            get { return _baseTime; }
        }

        public int Serial
        {
            get { return _serial; }
        }


        public override string ToString()
        {
            return String.Format("{0:yyyy-MM-dd HH:mm:ss.FFFFFFF}+{1}", this.BaseTime.ToLocalTime(), this.Serial);
        }


        public override int GetHashCode()
        {
            return HashCode.Combine(_baseTime, _serial);
        }


        public override bool Equals(object obj)
        {
            // Check for null
            if (obj == null) return false;

            // Check for type
            if (this.GetType() != obj.GetType()) return false;

            // Delegate to equality operator
            CMFSerial serial = (CMFSerial)obj;

            return (this == serial);
        }

        public bool Equals(CMFSerial serial) 
        {
            return (this == serial);
        }


        public static bool operator ==(CMFSerial operand1, CMFSerial operand2)
        {
            return ((operand1._baseTime == operand2._baseTime) && (operand1._serial == operand2._serial));
        }

        public static bool operator !=(CMFSerial operand1, CMFSerial operand2)
        {
            return !((operand1._baseTime == operand2._baseTime) && (operand1._serial == operand2._serial));
        }



        public static bool operator >=(CMFSerial operand1, CMFSerial operand2)
        {
            if (operand1._baseTime > operand2._baseTime)
                return true;
            else if ((operand1._baseTime == operand2._baseTime) && (operand1._serial > operand2._serial))
                return true;
            else if ((operand1._baseTime == operand2._baseTime) && (operand1._serial == operand2._serial))
                return true;
            else
                return false;
        }

        public static bool operator <=(CMFSerial operand1, CMFSerial operand2)
        {
            if (operand1._baseTime < operand2._baseTime)
                return true;
            else if ((operand1._baseTime == operand2._baseTime) && (operand1._serial < operand2._serial))
                return true;
            else if ((operand1._baseTime == operand2._baseTime) && (operand1._serial == operand2._serial))
                return true;
            else
                return false;
        }






        public static bool operator >(CMFSerial operand1, CMFSerial operand2)
        {
            if (operand1._baseTime > operand2._baseTime)
                return true;
            else if ((operand1._baseTime == operand2._baseTime) && (operand1._serial > operand2._serial))
                return true;
            else
                return false;
        }

        public static bool operator <(CMFSerial operand1, CMFSerial operand2)
        {
            if (operand1._baseTime < operand2._baseTime)
                return true;
            else if ((operand1._baseTime == operand2._baseTime) && (operand1._serial < operand2._serial))
                return true;
            else
                return false;
        }


        public static CMFSerial operator ++(CMFSerial operand1)
        {
            /* Alternative Algorythm: Generates incremental number after base time and resets 
             * number to 0 (with new base time) after ~4billion. This would generate data that 
             * isn't terribly compatible with "last modified" times */

            /*
            if (operand1._serial == int.MaxValue)
            {
                // OPTION 1: Reset serial back to zero and increment base time
                DateTime currentTime = DateTime.UtcNow;

                if (operand1._baseTime == currentTime)
                    throw new OverflowException("CMFSerial Overflow. Incremented Serial number too many times within smallest time resolution");

                operand1._baseTime = currentTime;
                operand1._serial = 0;

            }
            else
            {
                // OPTION 2: Increment serial
                operand1._serial++;
            }
            */

            // Get current system time (to approx 15ms precision).
            DateTime timeCurrent = DateTime.UtcNow;

            if (timeCurrent > operand1._baseTime)
            {
                operand1._baseTime = timeCurrent;
                operand1._serial = 0;
            }
            else
            {
                // Increment serial and "hope" that integer field does not overflow. It seems highly 
                // unlikely (if not impossible - on current hardware at least) that over 4 billion 
                // serial numbers could be generated in less than the smallest time increment (15 
                // milliseconds?). Overflow error would be raised in the event of such an occurance 
                // anyway.
                operand1._serial++;     
            }

            return operand1;
        }






    }
}
