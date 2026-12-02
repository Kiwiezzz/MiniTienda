using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniTienda.Enums
{
    public enum UserRole
    {
        user = 0,
        admin = 1,
        root = 2,
    }

    public enum RifType
    {
        V = 0,
        P = 1,
        E = 2,
        J = 3,
        G = 4,
    }

    public enum ProductStatus
    {
        Deleted = 0,
        Available = 1,
    }

    public enum ClientStatus
    {
        Deleted = 0,
        Available = 1,
    }
}
