using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AcessoSqlLib
{

    public class PeriodoInfo
    {
        private DateTime fInicio, fFim;
       
        public PeriodoInfo() 
         { fInicio = DateTime.Now;
         fFim = fInicio; }
       public PeriodoInfo(DateTime oInicio, DateTime oFim)
       {  
           fInicio = oInicio;
           Fim = oFim; 
       }  
        public PeriodoInfo AddAnos(int delta) 
        {
            PeriodoInfo result = new PeriodoInfo(this.Inicio, this.Fim);
            result.Inicio =  this.Inicio.AddYears(delta);
            result.Fim    = this.Fim.AddYears(delta);
            return result;
        }
        public PeriodoInfo AddMeses(int delta)
        {
            PeriodoInfo result = new PeriodoInfo(this.Inicio, this.Fim);
            result.Inicio = this.Inicio.AddMonths(delta);
            result.Fim   = this.Fim.AddMonths(delta);
            return result;
        }
        public PeriodoInfo AddDias(int delta)
        {
            PeriodoInfo result = new PeriodoInfo(this.Inicio, this.Fim);
            result.Inicio = this.Inicio.AddDays(delta);
            result.Fim   =  this.Fim.AddDays(delta);
            return result;
        }

        public DateTime Inicio
        {
            get { return  fInicio;}
            set { if (value > fFim) { fFim = value; } fInicio = value; }
        }
        public DateTime Fim
        {
            get { return fFim; }
            set { if (value < fInicio) { throw new ArgumentOutOfRangeException("Fim > Inicio!!! "); } fFim = value; }
        }
        public string CaptionPeriodo
        {
            get { 
                if (fInicio.Year == fFim.Year)
                   return  fInicio.ToString("mm")+" a "+ fFim.ToString("mm/yyyy");
                else
                   return fInicio.ToString("mm")+" a "+fFim.ToString("mm/yyyy");
                }
            
        }

    }     
   
    public enum PeriodosEnum  {Um , Dois , Tres , Quatro , Cinco,Seis,Sete,Oito,Nove,Dez,Onze };
    public enum FrequenciaPeriodo {nenhuma = 0 ,semanal = 7,quinzenal = 15 ,mensal=1,bimensal=2,trimestral=3,quadrimestral=4,semestral=6};

    public class FrequenciaPeriodoInfo 
    {
        private FrequenciaPeriodo fFrequencia;// = new FrequenciaPeriodo ();
        private PeriodoInfo fPeriodo;// = new PeriodoInfo();
        private List<PeriodoInfo> fPeriodoCollection;// = new List<PeriodoInfo>();

        public FrequenciaPeriodoInfo ()
        {
            fPeriodo = new PeriodoInfo();
            fFrequencia = FrequenciaPeriodo.nenhuma;
            fPeriodoCollection = new List<PeriodoInfo>();
            fPeriodoCollection.Add(fPeriodo);
        }
        public FrequenciaPeriodoInfo(PeriodoInfo oPeriodo, FrequenciaPeriodo oFrequencia)
        {
            fPeriodo = oPeriodo;
            fFrequencia = oFrequencia;
            fPeriodoCollection = new List<PeriodoInfo>();
            fPeriodoCollection.Add(fPeriodo);
            PreenchaColecao();
        }
        public DateTime Inicio()
        {
            return fPeriodo.Inicio;
        }
        public DateTime Fim()
        {
            return fPeriodo.Inicio;
        }
        public List<DateTime> ListMesesDate()
        {
            List<DateTime> meses = new List<DateTime>();
            DateTime inicio = fPeriodo.Inicio;
            while (inicio <= fPeriodo.Fim)
            {
               // if (inicio.Year+inicio.Month == fPeriodo.Fim.Year + fPeriodo.Fim.Month)
                 //   meses.Add(fPeriodo.Fim);
               // else 
                    meses.Add(inicio);
                inicio = inicio.AddMonths(1);
            }

            return meses;
        }
        public List<int> ListMeses()
        {
            List<int> meses = new List<int>();
            DateTime inicio = fPeriodo.Inicio;
            while (inicio <= fPeriodo.Fim)
            {
                meses.Add(inicio.Month);
                inicio = inicio.AddMonths(1);
            }

            return meses;
        }
        public List<PeriodoInfo> PeriodoInfoColecao
        {
            get { return fPeriodoCollection; }
        }

        public PeriodoInfo this[int index]        
        {
            get { return (PeriodoInfo)fPeriodoCollection[index]; }
            set { if (fPeriodo != value)  
                  {  fPeriodo = value;
                     fPeriodoCollection.Clear();
                     PreenchaColecao();
                  }
                }
        }
        public FrequenciaPeriodo Frequencia
        {
            get { return fFrequencia;}
            set
            {
                if (fFrequencia != value)
                {
                    fFrequencia = value;
                    fPeriodoCollection.Clear();
                    PreenchaColecao();
                }
            }
        }

        public int FrequenciaCount
        {
            get { return fPeriodoCollection.Count();}  
        }

       /* public int IndexNoPeriodo(DateTime oDate) 
        {  Para que serve???
        }*/

        private void PreenchaColecao ()
        {
            fPeriodoCollection.Clear();
           switch (fFrequencia)
           {
               case FrequenciaPeriodo.nenhuma :
                   fPeriodoCollection.Add(fPeriodo);
                   break;
              
               case FrequenciaPeriodo.quinzenal:
               case FrequenciaPeriodo.semanal:
                   {
                       PeriodoInfo oPeriodo = new PeriodoInfo(fPeriodo.Inicio, fPeriodo.Fim);      
                    //   int i = 15;
                     //if (fFrequencia = FrequenciaPeriodo.semanal)  i = 7;
                     oPeriodo = oPeriodo.AddDias((int)fFrequencia);
                     oPeriodo.Inicio = fPeriodo.Inicio;
                     fPeriodoCollection.Add(oPeriodo);
                     while (fPeriodoCollection[fPeriodoCollection.Count-1].Fim
                              < fPeriodo.Fim) 
                     {
                      fPeriodoCollection.Add(
                          fPeriodoCollection[fPeriodoCollection.Count-1].AddDias((int)fFrequencia));
                     } 
                     fPeriodoCollection[fPeriodoCollection.Count-1].Fim = fPeriodo.Fim;
                     
                       break;
                   }
               default:
                   {
                       PeriodoInfo oPeriodo = new PeriodoInfo(fPeriodo.Inicio, fPeriodo.Fim);
                       oPeriodo = oPeriodo.AddMeses((int)fFrequencia);
                       oPeriodo.Inicio = fPeriodo.Inicio;
                       fPeriodoCollection.Add(oPeriodo);
                       while (fPeriodoCollection[fPeriodoCollection.Count - 1].Fim
                                < fPeriodo.Fim)
                       {
                           fPeriodoCollection.Add(
                               fPeriodoCollection[fPeriodoCollection.Count - 1].AddMeses((int)fFrequencia));
                       }
                       fPeriodoCollection[fPeriodoCollection.Count - 1].Fim = fPeriodo.Fim;
                      
                       break;
                   }


           }


        }
        


    }


}
