using Microsoft.ML;
using System.Collections;
using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace poepart03
{
    public class training
    {

        private MLContext mlContext = new MLContext();
        private ITransformer model;
        ArrayList reply = new ArrayList();
        ArrayList ignore = new ArrayList();

        internal void Train()
        {
            throw new NotImplementedException();
        }



        // Training data class
        public class TrainingData
        {
            public string Question { get; set; }
            public string Answer { get; set; }
        }
    }
}
