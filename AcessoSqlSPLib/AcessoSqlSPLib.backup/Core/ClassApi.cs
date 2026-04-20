using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace AcessoSqlSPLib.Core
{
    static class ClassApi
    {
        static public Dictionary<string, object> decodifiqueParam(string query)
        {
            var result = new Dictionary<string, object>();
            int len;
            while (query.Contains(";"))
            {
                len = query.IndexOf(";");
                string par = query.Substring(0, len);
                query = query.Substring(len + 1);
                len = par.IndexOf("=");
                string key = par.Substring(0, len);
                string value = par.Substring(len + 1);
                result.Add(key.ToUpper(), value);
            }
            len = query.IndexOf("=");
            if (len > 1)
            {
                string key = query.Substring(0, len);
                string value = "";
                if ((len + 1) < query.Length)
                    value = query.Substring(len + 1);
                result.Add(key.ToUpper(), value);
            }
            return result;
        }

        static public Dictionary<string, string> Nomes_SP()
        {
            var result = new Dictionary<string, string>();





            result.Add("222", "[dbo].[FolhaClt_SoLeitura]");  // Antes folha_CLT (alterar nas chamadas)
            result.Add("1", "[dbo].[ProducaoCacau]");
            result.Add("221", "[dbo].[RetornaListaDados]");
            result.Add("220", "[dbo].[SalMinFgts]");
            result.Add("219", "[dbo].[TabelaInss]");
            result.Add("218", "[dbo].[PagRec]");
            result.Add("217", "[dbo].[Insumos_Atualize]");
            result.Add("216", "[dbo].[cacau.sp_RecarregueDisponivel]");
            result.Add("215", "[dbo].[sp_RelDeposito]");
            result.Add("214", "[dbo].[sp_SaidasInsumoPonto]");
            result.Add("213", "[dbo].[relatorio.sp_Disponivel]");
            result.Add("212", "[dbo].[Relatorio.sp_Disponivel_InfoSetores]");
            result.Add("211", "[dbo].[relatorio.sp_Disponivel_Novo]");

            result.Add("301", "[dbo].[ApiProducaoCacau]");

            result.Add("302", "[dbo].[ApiProdCacauDetalhe]");

            result.Add("333", "[dbo].[SAFRACACAU_V1]");   // Alterar numero desta chamada para 333
            result.Add("334", "[dbo].[SAFRACACAU_V3]");

            result.Add("401", "[dbo].[Relatorio_Timac]");

            result.Add("501", "[dbo].[Fiscal.Recarregue_Disponivel]");
            result.Add("502", "[dbo].[Fiscal.Recarregue_FazendaDisponivel]");

            result.Add("991", "[dbo].[DadosPlantasClone]");  // alterar numero desta chamada para 991
            return result;
        }






        static public Dictionary<string, Dictionary<string, SqlDbType>> ListaStoreProcedure()
        {

            var result = new Dictionary<string, Dictionary<string, SqlDbType>>();
            string key;
            Dictionary<string, SqlDbType> parametros = new Dictionary<string, SqlDbType>();
            key = "222"; //FolhaCLT_SOLEITURA
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@naograve", SqlDbType.Int);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "1"; //ProducaoCacau
            parametros.Add("@datade", SqlDbType.Date);
            parametros.Add("@dataate", SqlDbType.Date);
            parametros.Add("@nperiodo", SqlDbType.Int);
            parametros.Add("@prod", SqlDbType.NChar);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "221"; //RetornaListaDados
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@salmin", SqlDbType.Decimal);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "220"; //SalMinFgts 
            parametros.Add("@data", SqlDbType.Date);
            parametros.Add("@ntop", SqlDbType.Int);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "219"; //TabelaInss 
            parametros.Add("@data", SqlDbType.Date);
            result.Add(key, parametros);


            parametros = new Dictionary<string, SqlDbType>();
            key = "218"; //PagRec
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@tipo", SqlDbType.NChar);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "217"; //PagRec
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@cod", SqlDbType.NChar);
            parametros.Add("@indexescolha", SqlDbType.Int);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "216";
            parametros.Add("@Incluanolote", SqlDbType.Int);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "215";
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@deposito", SqlDbType.NChar);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "214";
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@setor", SqlDbType.NChar);
            result.Add(key, parametros);


            parametros = new Dictionary<string, SqlDbType>();
            key = "213";
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@prod", SqlDbType.NChar);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "212";
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@prod", SqlDbType.NChar);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "211";
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@prod", SqlDbType.NChar);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "333"; //[dbo].[SAFRACACAU_V1]
            parametros.Add("@datade", SqlDbType.Date);
            parametros.Add("@dataate", SqlDbType.Date);
            parametros.Add("@nperiodo", SqlDbType.Int);
            parametros.Add("@prod", SqlDbType.NChar);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "334"; //[dbo].[SAFRACACAU_V3] //vem acrescido da nova tabela plantio
            parametros.Add("@datade", SqlDbType.Date);
            parametros.Add("@dataate", SqlDbType.Date);
            parametros.Add("@nperiodo", SqlDbType.Int);
            parametros.Add("@prod", SqlDbType.NChar);
            result.Add(key, parametros);





            parametros = new Dictionary<string, SqlDbType>();
            key = "302"; //ApiProdCacauDetalhe (quadras)
            parametros.Add("@datade", SqlDbType.Date);
            parametros.Add("@dataate", SqlDbType.Date);
            parametros.Add("@nperiodo", SqlDbType.Int);
            parametros.Add("@prod", SqlDbType.NChar);
            parametros.Add("@parteAno", SqlDbType.Int);
            parametros.Add("@somatorio", SqlDbType.NChar);
            result.Add(key, parametros);

            // DIVERSAS TABELAS PARA O PrjSafraCacauNOVO 
            parametros = new Dictionary<string, SqlDbType>();
            key = "303"; //ProducaoCacau
            parametros.Add("@datade", SqlDbType.Date);
            parametros.Add("@dataate", SqlDbType.Date);
            parametros.Add("@nperiodo", SqlDbType.Int);
            parametros.Add("@prod", SqlDbType.NChar);
            result.Add(key, parametros);




            parametros = new Dictionary<string, SqlDbType>();
            key = "401"; //ApiGerencialSintetico
            parametros.Add("@inicio", SqlDbType.Date);
            parametros.Add("@fim", SqlDbType.Date);
            parametros.Add("@nopivot", SqlDbType.Int);
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "501"; //ApiGerencialSintetico
            result.Add(key, parametros);

            parametros = new Dictionary<string, SqlDbType>();
            key = "502"; //ApiGerencialSintetico
            result.Add(key, parametros);


            parametros = new Dictionary<string, SqlDbType>();
            key = "901"; //ApiGerencialSintetico
            parametros.Add("@setor", SqlDbType.NChar);
            parametros.Add("@quadra", SqlDbType.NChar);
            parametros.Add("@fila", SqlDbType.Int);
            parametros.Add("@dataAtual", SqlDbType.Date);
            parametros.Add("@maturidade", SqlDbType.Decimal);

            result.Add(key, parametros);


            return result;

        }

    }
}
