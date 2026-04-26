using System.Data;

namespace API.Dtos
{
    public class DalParameterReq
    {
        public string ParameterName { get; set; }
        public ParameterDirection Direction { get; set; }
        public DbType DbType { get; set; }
        public object Value { get; set; }
    }

    public class GenericSPReq
    {
        public DalParameterReq[]? Params { get; set; }
        public string StoredProcedure { get; set; }
    }
}
