using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tsc_OS_Test.equipment
{
    public interface IPlcCommunicator
    {
        bool ReadBool(string address);
        short ReadShort16(string address);
        int ReadInt32(string address);
        bool Write(string address, object value);
        bool TryReadBool(string address, out bool value);
    }
}
