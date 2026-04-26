using API.Dtos;
using API.Helper.Config;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace API.Dal.Context
{
    public class SpRequestService
    {
        private readonly ConnectionStrings _connectionString;

        public SpRequestService(IOptionsMonitor<ConnectionStrings> configSecret)
        {
            _connectionString = configSecret.CurrentValue;
        }

        public DataTable? GetData(GenericSPReq param)
        {
            DataSet ds;
            if (param.Params != null && param.Params.Length > 0)
            {
                return SqlCommand(GetSqlParameter(param.Params), param.StoredProcedure);
            }
            else
            {
                return SqlCommand(param.StoredProcedure);
            }
        }


        private DataTable? SqlCommand(SqlParameter[] Params, string storedProcedure)
        {
            using SqlConnection con = new SqlConnection(_connectionString.DefaultConnection);

            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand
            {
                Connection = con,
                CommandType = CommandType.StoredProcedure,
                CommandText = storedProcedure
            };
            cmd.Parameters.AddRange(Params);
            SqlDataAdapter da = new SqlDataAdapter
            {
                SelectCommand = cmd
            };
            da.Fill(ds);

            return BuildResponse(ds);
        }

        private DataTable? SqlCommand(string StoredProcedure)
        {
            using SqlConnection con = new SqlConnection(_connectionString.DefaultConnection);

            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand
            {
                Connection = con,
                CommandType = CommandType.StoredProcedure,
                CommandText = StoredProcedure
            };
            SqlDataAdapter da = new SqlDataAdapter
            {
                SelectCommand = cmd
            };
            da.Fill(ds);

            return BuildResponse(ds);
        }

        private SqlParameter[] GetSqlParameter(DalParameterReq[] param)
        {
            SqlParameter[] parm = new SqlParameter[param.Length];
            for (int i = 0; i < param.Length; i++)
            {
                parm[i] = new SqlParameter
                {
                    ParameterName = param[i].ParameterName,
                    Direction = param[i].Direction,
                    DbType = param[i].DbType,
                    Value = param[i].Value
                };
            }
            return parm;
        }

        private DataTable? BuildResponse(DataSet data)
        {
            List<DataTable> arr = new List<DataTable>();
            foreach (DataTable item in data.Tables)
            {
                arr.Add(item);
            }

            return arr.Count > 0 ? arr.ToArray()[0] : null;
        }

    }

    //public class ResponseData
    //{
    //    public DataTable[] Data { get; set; }


    //    public ResponseData(DataSet data)
    //    {
    //        List<DataTable> arr = new List<DataTable>();
    //        foreach (DataTable item in data.Tables)
    //        {
    //            arr.Add(item);
    //        }

    //        this.Data = arr.ToArray();

    //        DataTable[] res = arr.ToArray();

    //        //if (arr.Count > 0)
    //        //{
    //        //    this.Data = arr.ToArray();
    //        //}
    //        //else
    //        //{
    //        //    this.Data = arr.ToArray();
    //        //}
    //    }
    //    public ResponseData() { }
    //}


}
