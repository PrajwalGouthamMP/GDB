using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Business.Entities.Payees
{
    public enum PayeeStatus
    {
        DRAFTED,
        PENDING,
        ACTIVE,
        CANCELED,
        REMOVED,
        INACTIVE,


    }
}
