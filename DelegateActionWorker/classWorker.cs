using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegateActionWorker
{
    class classWorker
    {
        public delegate int WorkerDelegate(object x, object y);
        public WorkerDelegate _WorkerDelegate;
        int workerID;
        string workerName;
        DateTime workerBirthDay;
        public classWorker(int workerID, string workerName, DateTime workerBirthDay)
        {
            this.workerID = workerID;
            this.workerName = workerName;
            this.workerBirthDay = workerBirthDay;
        }

        public void Sorted(classWorker[] Array)
        {
            classWorker auxiliarWorker;
            for (int i = 0; i < Array.Length; i++)
            {
                for (int j = 0; j < Array.Length - 1; j++)
                {
                    if (_WorkerDelegate(Array[j], Array[j + 1]) == 1)
                    {
                        auxiliarWorker = Array[j];
                        Array[j] = Array[j + 1];
                        Array[j + 1] = auxiliarWorker;
                    }
                }
            }
        }
        
        public int CompareID(object x, object y)
        {
            return (((classWorker)x).workerID > ((classWorker)y).workerID) ? 1 : 0;
        }

        public int CompareName(object x, object y)
        {
            return 0;
        }

        public int CompareDate(object x, object y)
        {
            return 0;
        }

        public override string ToString()
        {
            return String.Format("ID: {0}\rNombre: {1}\rFecha de nacimiento: {2}", workerID, workerName, workerBirthDay.ToShortDateString());
        }

        public classWorker()
        {

        }
    }
}
