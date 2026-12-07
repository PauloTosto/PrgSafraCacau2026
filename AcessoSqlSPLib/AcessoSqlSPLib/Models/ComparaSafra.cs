using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient; 
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AcessoSqlSPLib.Models
{

    public class TransformaTabelasComparaSafra
    {
        public ComparaSafra comparaSafra { get; set; }
        public DataSet dataSet;

        public TransformaTabelasComparaSafra(ComparaSafra comparasafra)
        {
            comparaSafra = comparasafra;
        }
        public void criaTabelas()
        {
            // esta rotina é para manter a compatibilidade com o uso de DataTables no 
            // Browse p(

            // as 5 primeiras tabelas vem com as definiçoes de campos, sem os dados
            // as 2 ultimas tabelas vem completas
            // os dados das tabelas imcompletas correspondem aos Lists do comparasafra
            dataSet = new DataSet();
            List<DataTable> tabelas = new List<DataTable>();
            // Cria ass tabelas 
            foreach (DataTable dataschema in comparaSafra.Tabelas.Take(6))
            {
                DataTable tabela = new DataTable();
                string datatipo = "";
                foreach (DataRow row in dataschema.Rows)
                {
                    DataColumn mydatacolumn = new DataColumn();
                    mydatacolumn.ColumnName = row["ColumnName"].ToString().ToUpper();
                    mydatacolumn.ReadOnly = false;
                   int virgula = 0;
                    foreach (char ch in row["DataType"].ToString())
                    {
                        if (ch == (char)44) //virgula 
                        {
                            break;
                        }
                        virgula++;
                    }

                    if (virgula != 0)
                        datatipo = row["DataType"].ToString().Substring(0, virgula);
                    else
                        datatipo = row["DataType"].ToString();

                    if (datatipo.ToUpper() == "SYSTEM.STRING")
                    {
                        mydatacolumn.DataType = System.Type.GetType("System.String");
                        mydatacolumn.MaxLength = Convert.ToInt16(row["ColumnSize"]);

                    }
                    else
                    {
                        mydatacolumn.DataType =  System.Type.GetType(datatipo);
                    }
                    tabela.Columns.Add(mydatacolumn);
                }

                tabelas.Add(tabela);
            }

            int pesquisaCount = 0;
            if (comparaSafra.dadosQuadras.Count > 0)
            {
                tabelas[pesquisaCount].TableName = "PRODUTO";
                foreach (DadosQuadras obj in comparaSafra.dadosQuadras)
                {
                    DataRow orowInc = tabelas[pesquisaCount].NewRow();
                    orowInc["Aprove"] = obj.Aprove;
                    orowInc["Bom"] = obj.Bom;
                    orowInc["DataP"] = obj.DataP;
                    orowInc["Desaprove"] = obj.Desaprove;
                    orowInc["Filtro"] = obj.Filtro;
                    orowInc["Gleba"] = obj.Gleba;
                    orowInc["Lote"] = obj.Lote;
                    orowInc["Mofo"] = obj.Mofo;
                    orowInc["NQuant"] = obj.NQuant;
                    orowInc["Peq"] = obj.Peq;
                    orowInc["PeriodoN"] = obj.PeriodoN;
                    orowInc["Po"] = obj.Po;
                    orowInc["Qua"] = obj.Qua;
                    orowInc["Quant_Fr"] = obj.Quant_Fr;
                    orowInc["Quant_Pa"] = obj.Quant_Pa;
                    orowInc["Quant_Ri"] = obj.Quant_Ri;
                    orowInc["Safra"] = obj.Safra;
                    orowInc["Setor"] = obj.Setor;
                    orowInc["TipoProd"] = obj.TipoProd;
                    tabelas[pesquisaCount].Rows.Add(orowInc);
                }
            }
             
            pesquisaCount++;
            if (comparaSafra.producaoEmCursos.Count > 0)
            {
                tabelas[pesquisaCount].TableName = "EMCURSO"; // == producaoEmCursos
                foreach (ProducaoEmCurso obj in comparaSafra.producaoEmCursos)
                {
                    DataRow orowInc = tabelas[pesquisaCount].NewRow();
                    orowInc["DataP"] = obj.DataP;
                    orowInc["Filtro"] = obj.Filtro;
                    orowInc["Qua"] = obj.Qua;
                    orowInc["Setor"] = obj.Setor;
                    orowInc["TotProdVir"] = obj.TotProdVir;
                    orowInc["TotProdVir_Dalton"] = obj.TotProdVir_Dalton;
                    orowInc["TotProdVir_FINO"] = obj.TotProdVir_FINO;
                    // TIPO1 (cod 31): coluna so existe se a SP 334 ja foi atualizada -> guarda p/ degradar sem quebrar
                    if (tabelas[pesquisaCount].Columns.Contains("TotProdVir_TIPO1"))
                        orowInc["TotProdVir_TIPO1"] = obj.TotProdVir_TIPO1;
                    tabelas[pesquisaCount].Rows.Add(orowInc);
                }
            }
            pesquisaCount++; //areas
            if (comparaSafra.setorAreas.Count > 0)
            {
                tabelas[pesquisaCount].TableName = "AREAS"; // == SetorArea
                foreach (SetorArea obj in comparaSafra.setorAreas)
                {
                    DataRow orowInc = tabelas[pesquisaCount].NewRow();
                    orowInc["Filtro"] = obj.Filtro;
                    orowInc["Quadra"] = obj.Quadra;
                    orowInc["Setor"] = obj.Setor;
                    orowInc["TotArea"] = obj.TotArea;
                    tabelas[pesquisaCount].Rows.Add(orowInc);
                }
            }
            
            pesquisaCount++; //TipoCultura
            if (comparaSafra.tipoCulturas.Count > 0)
            {
                tabelas[pesquisaCount].TableName = "CULTURA"; // == SetorArea
                foreach (TipoCultura obj in comparaSafra.tipoCulturas)
                {
                    DataRow orowInc = tabelas[pesquisaCount].NewRow();
                    orowInc["Clonal"] = obj.Clonal;
                    orowInc["Cultura"] = obj.Cultura;
                    orowInc["Cult_Desc"] = obj.Cult_Desc;
                    orowInc["Inicio_Pro"] = obj.Inicio_Pro;
                    orowInc["Variedade"] = obj.Variedade;
                    orowInc["Var_Desc"] = obj.Var_Desc;
                    tabelas[pesquisaCount].Rows.Add(orowInc);
                }
            }
            
            pesquisaCount++; //Plantio
            if (comparaSafra.plantios.Count > 0)
            {
                tabelas[pesquisaCount].TableName = "PLANTIO"; // == SetorArea
                foreach (Plantio obj in comparaSafra.plantios)
                {
                    DataRow orowInc = tabelas[pesquisaCount].NewRow();
                    orowInc["Cultura"] = obj.Cultura;
                    orowInc["Data_plant"] = obj.Data_plant;
                    orowInc["Filtro"] = obj.Filtro;
                    orowInc["Qua"] = obj.Qua;
                    orowInc["TotPlantio"] = obj.TotPlantio;
                    orowInc["Variedade"] = obj.Variedade;
                    tabelas[pesquisaCount].Rows.Add(orowInc);
                }
            }
            pesquisaCount++; //Plantio
            if (comparaSafra.plantiosNovo.Count > 0)
            {
                tabelas[pesquisaCount].TableName = "NOVOPLANTIO"; // == SetorArea
                foreach (NovoPlantio obj in comparaSafra.plantiosNovo)
                {
                    DataRow orowInc = tabelas[pesquisaCount].NewRow();
                    orowInc["Adultas"] = obj.Adultas;
                    orowInc["Filtro"] = obj.Filtro;
                    orowInc["Novas"] = obj.Novas;
                    orowInc["Quadra"] = obj.Quadra;
                    orowInc["TotArea"] = obj.TotArea;
                    orowInc["TotPlantio"] = obj.TotPlantio;
                    tabelas[pesquisaCount].Rows.Add(orowInc);
                }
            }
            foreach (DataTable obj in tabelas)
            {
                dataSet.Tables.Add(obj);
            }
            // poe no dataset as tabelas tipoprod e setor desc que vieram com completas(dados)
            for (int i = 6; i < comparaSafra.Tabelas.Count; i++)
            {
                dataSet.Tables.Add(comparaSafra.Tabelas[i]);

            }

        }

    }
    public class ComparaSafra
    {
        //public DataSet Tabelas { get; set; }
        public IList<DataTable> Tabelas { get; set; } // schema das tabelas
        public IList<DadosQuadras> dadosQuadras { get; set; }
        public IList<ProducaoEmCurso> producaoEmCursos { get; set; }
        public IList<SetorArea> setorAreas { get; set; }

        public IList<TipoCultura> tipoCulturas { get; set; }

        public IList<Plantio> plantios { get; set; }
        public IList<NovoPlantio> plantiosNovo { get; set; }

        public ComparaSafra()
        {
            //  Tabelas = new DataSet();
            Tabelas = new List<DataTable>();
            dadosQuadras = new List<DadosQuadras>();
            producaoEmCursos = new List<ProducaoEmCurso>();
            setorAreas = new List<SetorArea>();
            tipoCulturas = new List<TipoCultura>();
            plantios = new List<Plantio>();
            plantiosNovo = new List<NovoPlantio>();
        }

    }




    public class ModelComparaSafra
    {
        public IList<DadosQuadras> dadosQuadras { get; set; }
        public IList<ProducaoEmCurso> producaoEmCursos { get; set; }
        public IList<SetorArea> setorAreas { get; set; }

        public IList<TipoCultura> tipoCulturas { get; set; }

        public IList<Plantio> plantios { get; set; }
        public IList<NovoPlantio> plantiosNovo { get; set; }

        public ModelComparaSafra()
        {
            dadosQuadras = new List<DadosQuadras>();
            producaoEmCursos = new List<ProducaoEmCurso>();
            setorAreas = new List<SetorArea>();
            tipoCulturas = new List<TipoCultura>();
            plantios = new List<Plantio>();
            plantiosNovo = new List<NovoPlantio>();
        }

    }

    public class DadosQuadras
    {
        public string Setor { get; set; }
        public string Safra { get; set; }
        public string Lote { get; set; }
        public string Gleba { get; set; }
        public string Qua { get; set; }

        public DateTime DataP { get; set; }
        public Int16 TipoProd { get; set; }
        public double Quant_Fr { get; set; }
        public double Quant_Ri { get; set; }
        public double Quant_Pa { get; set; }
        public double NQuant { get; set; }
        public double Aprove { get; set; }
        public double Desaprove { get; set; }
        public double Bom { get; set; }
        public double Peq { get; set; }
        public double Po { get; set; }
        public double Mofo { get; set; }
        public Int16 PeriodoN { get; set; }
        public Int16 Filtro { get; set; }

        public DadosQuadras() { }

        public DadosQuadras(SqlDataReader dr)
        {
            try
            {

                this.Setor = dr["SETOR"].ToString();
                this.Gleba = dr["Gleba"].ToString();
                this.Qua = dr["QUA"].ToString();
                this.Safra = dr["Safra"].ToString();
                this.Lote = dr["Lote"].ToString();

                if (!(Convert.IsDBNull(dr["DAtaP"])))
                {
                    this.DataP = Convert.ToDateTime(dr["DataP"]);
                }

                this.TipoProd = Convert.ToInt16(dr["TipoProd"]);

                this.Quant_Fr = Convert.ToDouble(dr["Quant_Fr"]);
                this.Quant_Ri = Convert.ToDouble(dr["Quant_Ri"]);
                this.Quant_Pa = Convert.ToDouble(dr["Quant_Pa"]);
                this.NQuant = Convert.ToDouble(dr["NQuant"]);
                this.Aprove = Convert.ToDouble(dr["Aprove"]);
                this.Desaprove = Convert.ToDouble(dr["Desaprove"]);
                this.Bom = Convert.ToDouble(dr["Bom"]);
                this.Peq = Convert.ToDouble(dr["Peq"]);
                this.Po = Convert.ToDouble(dr["Po"]);
                this.Mofo = Convert.ToDouble(dr["Mofo"]);
                this.PeriodoN = Convert.ToInt16(dr["PeriodoN"]);
                this.Filtro = Convert.ToInt16(dr["Filtro"]);

            }
            catch (Exception ex)
            {
                throw;
            }

        }
    }

    public class ProducaoEmCurso
    {
        public string Setor { get; set; }
        public string Qua { get; set; }
        public DateTime DataP { get; set; }
        public double TotProdVir { get; set; }
        public double TotProdVir_FINO { get; set; }
        public double TotProdVir_Dalton { get; set; }
        public double TotProdVir_TIPO1 { get; set; }
        public Int16 Filtro { get; set; }

        public ProducaoEmCurso() { }

        public ProducaoEmCurso(SqlDataReader dr)
        {
            try
            {
                this.Setor = dr["SETOR"].ToString();
                this.Qua = dr["QUA"].ToString();
                if (!(Convert.IsDBNull(dr["DATAP"])))
                    this.DataP = Convert.ToDateTime(dr["DATAP"]);
                if (!(Convert.IsDBNull(dr["TotProdVir"])))
                    this.TotProdVir = Convert.ToDouble(dr["TotProdVir"]);
                if (!(Convert.IsDBNull(dr["TotProdVir_FINO"])))
                    this.TotProdVir_FINO = Convert.ToDouble(dr["TotProdVir_FINO"]);
                if (!(Convert.IsDBNull(dr["TotProdVir_Dalton"])))
                    this.TotProdVir_Dalton = Convert.ToDouble(dr["TotProdVir_Dalton"]);
                if (!(Convert.IsDBNull(dr["TotProdVir_TIPO1"])))
                    this.TotProdVir_TIPO1 = Convert.ToDouble(dr["TotProdVir_TIPO1"]);
                if (!(Convert.IsDBNull(dr["Filtro"])))
                    this.Filtro = Convert.ToInt16(dr["Filtro"]);
            }
            catch (Exception ex)
            {
                throw;
            }

        }


    }
    public class SetorArea
    {
        public string Setor { get; set; }
        public string Quadra { get; set; }
        public double TotArea { get; set; }
        public Int16 Filtro { get; set; }

        public SetorArea() { }

        public SetorArea(SqlDataReader dr)
        {
            try
            {
                this.Setor = dr["SETOR"].ToString();
                this.Quadra = dr["QUADRA"].ToString();
                if (!(Convert.IsDBNull(dr["TotArea"])))
                { this.TotArea = Convert.ToDouble(dr["TotArea"]); }
                if (!(Convert.IsDBNull(dr["Filtro"])))
                    this.Filtro = Convert.ToInt16(dr["Filtro"]);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
    public class TipoCultura
    {
        public string Cultura { get; set; }
        public string Variedade { get; set; }
        public string Cult_Desc { get; set; }
        public string Var_Desc { get; set; }
        public Int16 Inicio_Pro { get; set; }
        public string Clonal { get; set; }
        public TipoCultura() { }
        public TipoCultura(SqlDataReader dr)
        {
            try
            {
                this.Cultura = dr["Cultura"].ToString();
                this.Variedade = dr["Variedade"].ToString();
                this.Cult_Desc = dr["Cult_Desc"].ToString();
                this.Var_Desc = dr["Var_Desc"].ToString();
                if (!(Convert.IsDBNull(dr["Inicio_Pro"])))
                    this.Inicio_Pro = Convert.ToInt16(dr["Inicio_Pro"]);
                this.Clonal = dr["Clonal"].ToString();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }


    public class Plantio
    {
        public string Qua { get; set; }
        public string Cultura { get; set; }
        public string Variedade { get; set; }

        public DateTime Data_plant { get; set; }

        public double TotPlantio { get; set; }

        public Int16 Filtro { get; set; }
        public Plantio() { }
        public Plantio(SqlDataReader dr)
        {
            try
            {
             
                this.Qua = dr["QUA"].ToString();
                this.Cultura = dr["Cultura"].ToString();
                this.Variedade = dr["Variedade"].ToString();
                if (!(Convert.IsDBNull(dr["Data_plant"])))
                {
                    this.Data_plant = Convert.ToDateTime(dr["Data_plant"]);
                }
                if (dr["TIPOMOV"].ToString() == "E")
                {
                    this.TotPlantio = Convert.ToDouble(dr["TotPlantio"]);
                }
                else
                {
                    this.TotPlantio = Convert.ToDouble(dr["TotPlantio"]) * -1;
                }
                if (!(Convert.IsDBNull(dr["Filtro"])))
                    this.Filtro = Convert.ToInt16(dr["Filtro"]);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }


    public class NovoPlantio
    {
        public string Quadra { get; set; }

        public double TotArea { get; set; }
        public double TotPlantio { get; set; }

        public double Novas { get; set; }
        public double Adultas { get; set; }

        public Int16 Filtro { get; set; }
        public NovoPlantio() { }
        public NovoPlantio(SqlDataReader dr)
        {
            try
            {

                this.Quadra = dr["QUADRA"].ToString();
                this.TotPlantio = Convert.ToDouble(dr["TotPlantio"]);
                this.TotArea = Convert.ToDouble(dr["TotArea"]);
                this.Novas = Convert.ToDouble(dr["Novas"]);
                this.Adultas = Convert.ToDouble(dr["Adultas"]);

                this.Filtro = Convert.ToInt16(dr["Filtro"]);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }




    // COMPARASAFRA BROWSE

    /// MODELO DAS EXIBIÇOES
    /// 

    public class CacauSafraBrowse
    {
        public string Setor { get; set; } //2
        public string Gleba { get; set; } //4
        public string Quadra { get; set; } //3

        public Int16 Tipo { get; set; }

        public string Descricao { get; set; } //3
        public double Area { get; set; }

        public double Plantas { get; set; }

        public double Novas { get; set; }

        public double ProdVir { get; set; }

        public double ProdVir_Fino { get; set; }

        public double ProdVir_Dalton { get; set; }

        public double ProdVir_Tipo1 { get; set; }

        public double Adultas { get; set; }
    
        public IList<QuantPeriodo> quantPeriodos { get; set; }

        public double QuantNovo { get; set; }
        public IList<ProdutividadePeriodo> produtividadePeriodos { get; set; }

        public Int16 Filtro { get; set; }

        public double ProdutivNovo { get; set; }

        public double ProdPlantNovo { get; set; }

        public CacauSafraBrowse( ) {
            quantPeriodos = new List<QuantPeriodo>();

            produtividadePeriodos = new List<ProdutividadePeriodo>();
        }
        public CacauSafraBrowse(int nperiodo)
        {
            quantPeriodos = new List<QuantPeriodo>();
            for (int i = 0; i < nperiodo; i++)
            {
                QuantPeriodo obj = new QuantPeriodo(i);
                quantPeriodos.Add(obj);

            } 
            produtividadePeriodos = new List<ProdutividadePeriodo>();
            for (int i = 0; i < nperiodo; i++)
            {
                ProdutividadePeriodo obj = new ProdutividadePeriodo(i);
                produtividadePeriodos.Add(obj);

            }



        }

    }

   
          
    public class QuantPeriodo
    {
       // public IList<double> quantPeriodos { get; set; }
        public double Quant { get ; set; }
        public int Periodo { get; set; }
        public QuantPeriodo(int nperiodo)
        {
           /* quantPeriodos = new List<double>();
            for (int i = 0; i < nperiodo; i++)
            {
                quantPeriodos.Add(0);
            }*/
            Periodo = nperiodo;
        }
    }

    public class ProdutividadePeriodo
    {
        public double Produtiv { get; set; }
        public double ProdPlant { get; set; }
        public int PosSetor { get; set; }
        public int PosGeral { get; set; }
        public int Periodo { get; set; }
        public ProdutividadePeriodo(int nperiodo)
        {
            Periodo = nperiodo;
            Produtiv = 0;
            ProdPlant = 0;
            PosSetor = 0;
            PosGeral = 0;
            Periodo = nperiodo;

        }


    }



    
            // Create new DataColumn, set DataType, ColumnName and add to DataTable.
            





}
