using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Common;
using System.Collections;
using System.Windows.Forms;
using System.Data.OleDb;

namespace PrjSafraCacau1


{

    
    public class TAtualizaFolha
    {
        public const DayOfWeek _DIADASEMANA = DayOfWeek.Thursday;
        public const DayOfWeek _DIAFIMDASEMANA = DayOfWeek.Wednesday;
        DataSet oTabelasAux;
        Dictionary<string, TCLTCodigo> FCLTCodigo;
        private Dictionary<string ,ClassTrab> ListaTrab;
        public DateTime inicio,fim;
        public DataSet dsTrabalhistas;

        public Dictionary<string, TCLTCodigo> CLTCodig 
        { get 
           {
               return FCLTCodigo;
           } 
        }



         public DataTable Modelo 
        { get 
           {
            return oTabelasAux.Tables["MODELO"];
           } 
        }

         public DataTable Servico
         {
             get
             {
                 return oTabelasAux.Tables["SERVIC"];
             }
         }

        public TAtualizaFolha(DateTime oinicio,DateTime ofim)
        {
      //      oTabelasAux = TDataControlReduzido.TabelasCLT();
        //    FCLTCodigo = TDataControlReduzido.GetDict_CLTCodigo();
            ListaTrab = new Dictionary<string, ClassTrab>();
            inicio = oinicio;
            fim = ofim;
        }

        public class TCLTCodigo : Object
        {
            public string indcod;
            public string desccod;
            public double diarias; //currency
            public double horas50;
            public double horas100;
            public double horasfe;
            public double horas_efetivas;
            public string compati;
         //   public double quant;
        }
        public class TCLTGleba : Object
        {
            public string ok;
            public double diarias; 
            public double horas50;
            public double horas100;
            public double horasfe;
            public double horas_efetivas;
            public double quant;
            public double vlrdiaria;
            public TCLTGleba()
            {
                ok = "";
                diarias = 0.0F;
                horas_efetivas = 0.0F;
                horas50 = 0.0F;
                horas100 = 0.0F;
                horasfe = 0.0F;
                horas_efetivas = 0.0F;
                quant = 0.0F;
                vlrdiaria = 0.0F;
            }
        }
      

        
        public class TObjPonto:Object
       {
           public DateTime semana;
           public DateTime inicio_semana;
           public DateTime fim_semana;
           public Boolean temdomingo;
           public int inddomingo;
           public decimal horas_padrao; //currency
           public int ndias;
           public int diainicial;
           public int diafinal;
       }

        public class TDiaCodigo : Object
        {
            public ArrayList VetCod;//array of string
            public double diarias;
            public double horas_extra;
            public TDiaCodigo()
            {
                diarias = 0.0F;
                horas_extra = 0.0F;
                VetCod = new ArrayList();
               
            }
        }
        public class TObjVet3
        {
            public string ponto;
            public List<TDiaCodigo> Dados;
            public TObjVet3()
            {
                ponto = "";
                Dados = new List<TDiaCodigo>();
                for (int z = 0; z < 7; z++) //  TObjPonto(Campo_Mov[j]).Ndias do // ?? indexacao do dia sera a partir de zero?
                {
                    TDiaCodigo DiaCodigo = new TDiaCodigo();
                    DiaCodigo.VetCod.Add("  ");
                    Dados.Add(DiaCodigo);
                }
            }
        }

        public class ClassTrab
        {
            public int FI, FE, Doenca;
            public List<TObjVet3> Vet3;
            public Dictionary<string, ClassGleba> Vet2;
            public ClassTrab( Int16 semanas)
            {
                FI = 0;
                FE = 0;
                Doenca = 0;
                Vet3 = new List<TObjVet3>();
                Vet2 = new Dictionary<string, ClassGleba>();
                for (int i = 0; i <= semanas; i++)
                {
                    TObjVet3 oVet3 = new TObjVet3();
                    /*for (int z = 0; z < 7; z++) //  TObjPonto(Campo_Mov[j]).Ndias do // ?? indexacao do dia sera a partir de zero?
                    {
                        TDiaCodigo DiaCodigo = new TDiaCodigo();
                        DiaCodigo.VetCod.Add("  ");
                        oVet3.Dados.Add(DiaCodigo);
                    }*/
                    Vet3.Add(oVet3);
                }
            }
          /*  public void Atualize(Dictionary<DateTime, TObjPonto> ListPonto)
            {
                for (int i = 0; i <= ListPonto.Count; i++)
                {
                    TObjVet3 oVet3 = new TObjVet3();
                   
                    Vet3.Add(oVet3);
                }
            }*/



        }
        public class ClassGleba
        { 
           public string fazmov;
            public string bl;
            public string num_mod;
            public string codser;
            public List<TCLTGleba> Semana;
            public ClassGleba(Int16 semanas)
            {
                Semana = new List<TCLTGleba>();
                for (int i = 0; i <= semanas; i++)
                {
                    TCLTGleba ocltgleba = new TCLTGleba();
                    Semana.Add(ocltgleba);
                }
            }
        }
        public static DateTime DiaDoPonto(DateTime tdata, DayOfWeek tconst)
        {
            DateTime result = tdata;
            while (result.DayOfWeek != tconst)   //Wednesday"
                   result = result.AddDays(-1);
            return result;
        }

       /* public static DataTable ProvQuadra()
        {
            DataTable result = new DataTable("PVQUEM1");
            result.Columns.Add(Coluna(typeof(string), "SETOR", 2, false));
            result.Columns.Add(Coluna(typeof(string), "CENTRO", 4, false));
            result.Columns.Add(Coluna(typeof(string), "BL", 3, false));
            result.Columns.Add(Coluna(typeof(string), "TIPO", 1, false));   // "D"/"E"
            result.Columns.Add(Coluna(typeof(string), "NUM_MOD", 3, false));
            result.Columns.Add(Coluna(typeof(string), "CODSER", 3, false));
            result.Columns.Add(Coluna(typeof(DateTime), "PINICIO", 0, false));
            result.Columns.Add(Coluna(typeof(DateTime), "PFIM",  0, false));
            result.Columns.Add(Coluna(typeof(DateTime), "DTAINICIO",  0, false));
            result.Columns.Add(Coluna(typeof(DateTime), "DTAFIM",  0, false));
            result.Columns.Add(Coluna(typeof(Single), "HORAS", 0, false));
            result.Columns.Add(Coluna(typeof(Single), "DIARIAS",  0, false));
            result.Columns.Add(Coluna(typeof(Single), "QUANT",  0, false));
            result.Columns.Add(Coluna(typeof(Single), "PRODUT",  0, false));
            result.Columns.Add(Coluna(typeof(Single), "AREA",  0, false));
            result.Columns.Add(Coluna(typeof(Single), "PRODAREA",  0, false));
            return result;
        }
       
        */
        public static Dictionary<DateTime, TAtualizaFolha.TObjPonto> Peg_Ponto_LongoPeriodo(DateTime tdata, DateTime tdata2)
        {
            Dictionary<DateTime, TAtualizaFolha.TObjPonto> result = new Dictionary<DateTime,TObjPonto>();
            DateTime fim = DiaDoPonto(tdata2, _DIAFIMDASEMANA);
            DateTime inicio = tdata;
            tdata = DiaDoPonto(tdata, _DIADASEMANA);
            TObjPonto oponto;
            while (tdata < fim)
            {
                oponto = new TObjPonto();
                oponto.semana = tdata;
                oponto.temdomingo = false;
                oponto.inddomingo = 0;
                oponto.inicio_semana = tdata;
                oponto.horas_padrao = 44;
                oponto.ndias = 0;
                oponto.fim_semana = oponto.inicio_semana.AddDays(6);
                if (inicio > oponto.inicio_semana)
                    oponto.inicio_semana = inicio;
                if (fim < oponto.fim_semana)
                    oponto.fim_semana = fim;
                oponto.ndias = (oponto.fim_semana - oponto.inicio_semana).Days+1;
                oponto.diainicial = (7 - oponto.ndias) + 1;
                if ((oponto.fim_semana == fim) && (oponto.ndias != 7)) oponto.diainicial = 1;
                oponto.diafinal = oponto.diainicial + oponto.ndias - 1;
                while (((oponto.inicio_semana.AddDays(oponto.inddomingo)) <= oponto.fim_semana) && (!oponto.temdomingo))
                {
                    if (oponto.inicio_semana.AddDays(oponto.inddomingo).DayOfWeek == DayOfWeek.Sunday)
                    {
                        oponto.temdomingo = true;
                        break;
                    }
                    oponto.inddomingo += 1;
                }

                if (!oponto.temdomingo) oponto.inddomingo = 0;
                else
                    oponto.inddomingo = oponto.diainicial + oponto.inddomingo;

                result.Add(tdata.Date, oponto);
                tdata = tdata.AddDays(7);
            }
            ICollection<TObjPonto> pontos =  result.Values;
            oponto = pontos.First();
            if (oponto.temdomingo)
            {
                int j = 0;
                oponto.horas_padrao = 0M;
                while ((oponto.inicio_semana.AddDays(j)) <= oponto.fim_semana)
                {
                    if (oponto.inicio_semana.AddDays(j).DayOfWeek != DayOfWeek.Sunday)
                        if (oponto.inicio_semana.AddDays(j).DayOfWeek != DayOfWeek.Saturday)
                            oponto.horas_padrao = oponto.horas_padrao + 4;
                        else
                            oponto.horas_padrao = oponto.horas_padrao + 8;
                    j += 1;
                }
            }
            oponto = pontos.Last();
            if (oponto.temdomingo)
            {
                int j = 0;
                oponto.horas_padrao = 0M;
                while ((oponto.inicio_semana.AddDays(j)) <= oponto.fim_semana)
                {
                    if (oponto.inicio_semana.AddDays(j).DayOfWeek != DayOfWeek.Sunday)
                        if (oponto.inicio_semana.AddDays(j).DayOfWeek != DayOfWeek.Saturday)
                            oponto.horas_padrao = oponto.horas_padrao + 4;
                        else
                            oponto.horas_padrao = oponto.horas_padrao + 8;
                    j += 1;
                }
            }
           
            return result;
        }

        public static TObjPonto Peg_PontoDireto(DateTime tdata,TObjPonto [] Pontos)
        {
            TObjPonto result = null;
            for (int i = Pontos.Length-1; i >=0; i--)
            {
                if (tdata.Date == Pontos[i].semana.Date)
                {
                    result = Pontos[i];
                    break;
                }
            }
            return result;
        }

        public csQuadras DadosProdQuadra(string tquadra, string tcodser, string tnum, DateTime dtaponto, DateTime dtafim)
        {
            string tcult="";
            string tunid = ServicoUnid(tcodser);
            if (tunid.Substring(1, 2) == "PL")
                tunid = "PL";
            else
                if (tunid.Substring(1, 3) == "TAR")
                    tunid = "TAR";
                else
                    if (tunid.Substring(1, 2) == "CX")
                        tunid = "CX";
            if (tnum.Trim() != "") { tcult = ModeloCultura(tnum); };
            csQuadras result = new csQuadras(tquadra,tcodser, tnum, tunid, tcult, dtaponto, dtafim);
            return result;
        }

        public string ServicoUnid(string fcodser)
        {
            DataRow orow = Servico.Rows.Find(new object[] { fcodser});
            if (orow == null) return "";
            return orow["UNID"].ToString();

        }
        public string ModeloCultura(string fnum)
        {
            DataRow[] orow = Modelo.Select("(NUM = '" + fnum + "') AND (COD = '')");
             //Modelo.Rows.Find(new object [] {fnum,""}); 
            if (orow == null) return "";
            return orow[0]["DESC"].ToString();
        }


      /*  public DataSet PegDadosEstatistica(DateTime inicio, DateTime fim)
        {
            //Dictionary<string, TTrab> ListTrab = new Dictionary<string, TTrab>();

            DateTime linicio = TAtualizaFolha.DiaDoPonto(inicio, TAtualizaFolha._DIADASEMANA);//ENCodeDate(ano,mes,1);
            DateTime lfim = TAtualizaFolha.DiaDoPonto(fim, TAtualizaFolha._DIAFIMDASEMANA);  //UltimoDiaMes(tdata);

            //rever...
          //  return TDataControlReduzido.Get_CLTPontosPeriodo(linicio, lfim, "D");
        }

          public DataSet PegDadosGeraValor(DateTime inicio, DateTime fim)
        {
            //Dictionary<string, TTrab> ListTrab = new Dictionary<string, TTrab>();

            DateTime linicio = TAtualizaFolha.DiaDoPonto(inicio, TAtualizaFolha._DIADASEMANA);//ENCodeDate(ano,mes,1);
            DateTime lfim = TAtualizaFolha.DiaDoPonto(fim, TAtualizaFolha._DIAFIMDASEMANA);  //UltimoDiaMes(tdata);

            //rever...
          //  return TDataControlReduzido.GeraValor_CLTPontosPeriodo(linicio, lfim, "D");
        }
        */
        /*
          public void GeraValores()
          {
              ListaTrab.Clear();
            //  DataSet dsCltPonto = TDataControlReduzido.GeraValor_CLTPontosPeriodo(inicio, fim, "D");
              //    DataTable dtCLTCodig = CLTCodig;
              Dictionary<string, TCLTCodigo> ListCodigo = CLTCodig;
              Dictionary<DateTime, TObjPonto> ListPonto = Peg_Ponto_LongoPeriodo(inicio, fim);
              TObjPonto oponto = null;
              string chavetarefa = string.Empty;
              ClassTrab otrab;
              ClassGleba ogleba;
              ArrayList vet_sabado = new ArrayList();
              for (int i = 1; i <= 4; i++)
                  vet_sabado.Add(" " + i.ToString());
              for (int i = 1; i <= 9; i++)
                  vet_sabado.Add("." + i.ToString());

              //DataTable dtcltponto = dsCltPonto.Tables[0];
              DateTime comparadta = DateTime.MinValue;
              Int16 indsemana = -1;
              for (int z = 0; z < dtcltponto.Rows.Count; z++)
              {
                  DataRow ponto = dtcltponto.Rows[z];
                  if (comparadta != Convert.ToDateTime(ponto["DATA"]))
                  {
                      comparadta = Convert.ToDateTime(ponto["DATA"]);
                      indsemana += 1;
                      oponto = ListPonto[comparadta.Date];
                      if (oponto == null)
                      {
                          MessageBox.Show("Erro pegada dias ponto");
                          return;
                      }

                  }
                  if (!(ListaTrab.ContainsKey(Convert.ToString(ponto["TRAB"]))))
                  {
                      otrab = new ClassTrab(Convert.ToInt16(ListPonto.Count));
                      ListaTrab.Add(Convert.ToString(ponto["TRAB"]), otrab);
                  }
                  else
                      otrab = ListaTrab[Convert.ToString(ponto["TRAB"])];

                  if (!otrab.Vet2.ContainsKey(Convert.ToString(ponto["FAZMOV"]) + Convert.ToString(ponto["BL"]) +
                              Convert.ToString(ponto["NUM_MOD"]) + Convert.ToString(ponto["CODSER"])))
                  {
                      ogleba = new ClassGleba(Convert.ToInt16(ListPonto.Count));
                      ogleba.fazmov = Convert.ToString(ponto["FAZMOV"]);
                      ogleba.bl = Convert.ToString(ponto["BL"]);
                      ogleba.num_mod = Convert.ToString(ponto["NUM_MOD"]);
                      ogleba.codser = Convert.ToString(ponto["CODSER"]);
                  }
                  else
                      ogleba = otrab.Vet2[Convert.ToString(ponto["FAZMOV"]) + Convert.ToString(ponto["BL"]) +
                              Convert.ToString(ponto["NUM_MOD"]) + Convert.ToString(ponto["CODSER"])];

                  TCLTGleba codgleba = ogleba.Semana[indsemana];
                  if (!(Convert.ToDouble(ponto["QUANT"]) == 0.0F))
                      codgleba.quant = codgleba.quant + Convert.ToDouble(ponto["QUANT"]);
                  if (!(Convert.ToString(ponto["OK"]) == ""))
                  {
                      codgleba.quant = codgleba.quant;//+Convert.ToDouble(ponto["QUANT"]);
                      //   PegQuantidade(FieldbyName('BL').asString,FieldbyName('CODSER').asString,FieldbyName('NUM_MOD').asString,oponto.semana,oponto.semana);
                      codgleba.ok = "X";

                  }

                  //PAREI AQUI!!!

                  //double horas_efetivas = 0;
                  //int ultimodia_efetivo = 0;
                 // int primeirodia_efetivo = 0;
                  int j;
                  for (j = oponto.diainicial; j <= oponto.diafinal; j++)
                  {
                      string campo = "DIA" + j.ToString().Trim();
                      if ((ponto[campo] == null) || (ponto[campo].ToString().Trim() == "")) continue;
                      TAtualizaFolha.TCLTCodigo ocodigo = ListCodigo[ponto[campo].ToString()];
                      // DataRow orow = dtCLTCodig.Rows.Find(ponto[campo]);
                      if (ocodigo == null)
                      {
                          MessageBox.Show("Tabela de Codigo Incoerente :" + Convert.ToString(ponto[campo]));
                          continue;
                      }
                      TDiaCodigo DiaCodigo = otrab.Vet3[indsemana].Dados[j-1];
                      //DiaCodigo.
                      if ((ocodigo.horas50 == 0) && (ocodigo.horas100 == 0))
                      {
                          if (DiaCodigo.VetCod.IndexOf(ocodigo.indcod) < 0)
                              DiaCodigo.VetCod.Add(ocodigo.indcod);
                      }
                      bool desconta_remun = false;
                      if (ocodigo.indcod == "FI")
                      {
                          otrab.FI = otrab.FI + 1;
                          desconta_remun = true;

                      }
                      if (ocodigo.indcod == "A")
                      {
                          otrab.Doenca = otrab.Doenca + 1;
                      }
                      if (ocodigo.indcod == "FE")
                      {
                          otrab.FE = otrab.FE + 1;
                          if (j == oponto.inddomingo)
                              desconta_remun = true;
                      }

                      // horario normal

                      if (ocodigo.diarias > 0)
                      {
                          if ((oponto.inddomingo == j) && (ocodigo.horas_efetivas > 0))
                          {
                              codgleba.horasfe = codgleba.horasfe + ocodigo.diarias;
                              DiaCodigo.horas_extra = DiaCodigo.horas_extra + ocodigo.diarias;
                          }
                          else       // caso de sabado
                              if (((oponto.inddomingo - 1) == j) && (vet_sabado.IndexOf(ocodigo.indcod) != -1))
                              {
                                  codgleba.diarias = codgleba.diarias + (ocodigo.diarias * 2);
                                  DiaCodigo.diarias = DiaCodigo.diarias + (ocodigo.diarias * 2);
                              }
                              else
                              {
                                  codgleba.diarias = codgleba.diarias + ocodigo.diarias;
                                  DiaCodigo.diarias = DiaCodigo.diarias + ocodigo.diarias;
                              }
                      }
                      if (ocodigo.horasfe > 0)
                      {
                          codgleba.horasfe = codgleba.horasfe + ocodigo.horasfe;
                          DiaCodigo.horas_extra = DiaCodigo.horas_extra + ocodigo.horasfe;
                      }

                      if (ocodigo.horas50 > 0)
                      {
                          codgleba.horas50 = codgleba.horas50 + ocodigo.horas50;
                          //    DiaCodigo.horas_Extra = DiaCodigo.horas_Extra + ocodigo.horas50;
                      }
                      if (ocodigo.horas100 > 0)
                      {
                          codgleba.horas100 = codgleba.horas100 + ocodigo.horas100;
                          //DiaCodigo.horas_extra = DiaCodigo.horas_Extra + ocodigo.horas100;
                      }

                      // horas EFETIVAMENTE TRABALHADAS
                      if (ocodigo.horas_efetivas > 0)
                      {
                          if (((oponto.inddomingo - 1) == j) && (ocodigo.indcod == "X "))
                              codgleba.horas_efetivas = codgleba.horas_efetivas + (ocodigo.horas_efetivas / 2);
                          else
                              codgleba.horas_efetivas = codgleba.horas_efetivas + ocodigo.horas_efetivas;
                      }
                      otrab.Vet3[indsemana].Dados[j-1] = DiaCodigo;//j-1
                  }
                  ogleba.Semana[indsemana] = codgleba;
                  otrab.Vet2[Convert.ToString(ponto["FAZMOV"]) + Convert.ToString(ponto["BL"]) +
                              Convert.ToString(ponto["NUM_MOD"]) + Convert.ToString(ponto["CODSER"])] = ogleba;
         
                  ListaTrab[Convert.ToString(ponto["TRAB"])] = otrab;
              }
              // preencher o campo ponto do mes
              foreach (KeyValuePair<string, ClassTrab> k_otrab in ListaTrab)
              {
                  int indponto = -1;
                  foreach  (KeyValuePair<DateTime,TObjPonto>k_ponto in ListPonto)
                  {
                      indponto += 1;
                      oponto = k_ponto.Value;
                      otrab = k_otrab.Value;
                      otrab.Vet3[indponto].ponto = "";
                      for (int j = oponto.diainicial; j <= oponto.diafinal; j++)
                      {
                          TDiaCodigo DiaCodigo = otrab.Vet3[indsemana].Dados[j - 1];
                          if (DiaCodigo.VetCod.Count == 1)       //complete á direita
                              otrab.Vet3[indponto].ponto = otrab.Vet3[indponto].ponto + DiaCodigo.VetCod[0].ToString().PadRight(2,char.Parse(" "));
                          else
                          {
                              if (DiaCodigo.diarias != 0)
                              {
                                  if (DiaCodigo.diarias == 8)
                                  {
                                      bool tret = false;
                                      for (int z = 0; z < DiaCodigo.VetCod.Count; z++)
                                      {
                                          if (DiaCodigo.VetCod[z].ToString().PadRight(2, char.Parse(" ")) == "R ")
                                          {
                                              tret = true;
                                              break;
                                          }
                                      }
                                      if (!tret)
                                          otrab.Vet3[indponto].ponto = otrab.Vet3[indponto].ponto + "X ";
                                      else
                                          otrab.Vet3[indponto].ponto = otrab.Vet3[indponto].ponto + "R ";
                                  }
                                  else
                                  {
                                      Boolean tret = false;
                                      foreach (KeyValuePair<string, TCLTCodigo> k_cltcodigo in ListCodigo)
                                      {
                                          if (k_cltcodigo.Value.diarias == DiaCodigo.diarias)
                                          {
                                              otrab.Vet3[indponto].ponto = otrab.Vet3[indponto].ponto + k_cltcodigo.Value.indcod;
                                              tret = true;
                                              break;
                                          }
                                      }
                                      if (tret == false)
                                      {
                                          if (DiaCodigo.diarias > 8) otrab.Vet3[indponto].ponto = otrab.Vet3[indponto].ponto + "X+";
                                          else
                                          {
                                              MessageBox.Show("Nao Identificado Simbolo para Horas PAgas:");
                                              otrab.Vet3[indponto].ponto = otrab.Vet3[indponto].ponto + "? ";
                                          }
                                      }
                                  }

                              }
                              else
                              {
                                  for (int z = 0; z < DiaCodigo.VetCod.Count; z++)
                                  {
                                      if (DiaCodigo.VetCod[z] != "R ")
                                      {
                                          otrab.Vet3[indponto].ponto = otrab.Vet3[indponto].ponto + DiaCodigo.VetCod[z];
                                          break;
                                      }
                                  }
                                      
                              }
                          
                          }
                      }
                  }
              }
    
          }



/*          public static DataColumn Coluna(Type otipo, string onome, int omaxlength, Boolean oreadonly)
        {
            DataColumn ocoluna = new DataColumn();
            try
            {
                ocoluna.DataType = otipo;
                ocoluna.ColumnName = onome;
                if (!((Convert.IsDBNull(omaxlength)) || (omaxlength == 0)))
                    ocoluna.MaxLength = omaxlength;
                if (!Convert.IsDBNull(oreadonly))
                    ocoluna.ReadOnly = oreadonly;
                return ocoluna;
            }
            catch (Exception)
            {

                throw new Exception("Erro Criação Coluna");
            }

        }

        */
 

        }
    public class csQuadras
    {
        string fquadra, fcodser, fnum, funid, fcult;
        DateTime finicio, ffim;
        double farea, fprod, fprod_area;

        public string unidade { get { return funid; } }
        public string cult { get { return fcult; } }
        public DateTime inicio { get { return finicio; } }
        public DateTime fim { get { return ffim; } }
        public double area
        {
            get
            {
                if (fquadra.Trim() == "") return 0;
                if (farea == 0)
                    farea = Math.Round((2.333F * TDataControlReduzido.peghectares(fquadra)), 4);
                return farea;
            }
        }
        public double producao
        {
            get
            {
                if (funid.Trim() != "CX")
                    fprod = 0;
                else
                    if (fprod == 0)
                        fprod = TDataControlReduzido.pegcaixas(fquadra, finicio, ffim);
                return fprod;
            }
        }
        public double prod_area
        {
            get
            {
                if ((producao != 0) && (area != 0))
                    fprod_area = (producao / area);  // caixas/tarefas
                else fprod_area = 0;
                return fprod_area;
            }
        }
        public double quant
        {
            get
            {
                double result = 0;
                if ((funid.Trim() == "PL") && (fcult.Trim() != ""))
                    result = TDataControlReduzido.pegplantas(fquadra, fcult);
                else
                    if (funid.Trim() == "TAR")
                        result = area;
                    else
                        if (funid.Trim() == "CX")
                            result = producao;
                return result;
            }
        }
        public csQuadras(string tquadra, string tcodser, string tnum, string tunid, string tcult, DateTime dtaponto, DateTime dtafim)
        {
            fquadra = tquadra;
            fcodser = tcodser;
            fnum = tnum;
            finicio = dtaponto;
            ffim = dtafim;
            funid = tunid;
            farea = 0;
            fcult = "";
            fprod_area = 0;
            fprod = 0;
            if (fcodser.Trim() == "")
                fcult = "";
            fcult = tcult;
        }


     
    }
       }
