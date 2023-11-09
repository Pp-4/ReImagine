using System;
using System.IO;
using System.Reflection;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Emit;
using Microsoft.CodeAnalysis.Text;
using Microsoft.CodeAnalysis;

namespace ReImagine
{
    public class CodeCompilation
    {
        public static void Kompilacja()
        {
            // Tworzymy przykładową macierz.
            double[,] matrix = new double[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            double[,] passes = new double[3, 3];

            // Przykładowy tekst wprowadzony przez użytkownika.
            string userCommand = "2";

            // Tworzymy kod źródłowy metody w formie SyntaxTree.
            string code = $@"
            using System;

            public class DynamicMethod
            {{
                public static void Execute(ref double[,] matrix,ref double[,] passes)
                {{
                    for(int i=0;i<3;i++){{
                       for(int j=0;j<3;j++){{
                            while(matrix[i,j]<10){{
                                matrix[i,j] += (int){userCommand};
                                passes[i,j] +=1;
                            }}
                            
                        }}
                     }}
                }}
            }}
        ";
            SyntaxTree syntaxTree = CSharpSyntaxTree.ParseText(code);//

            // Tworzymy kompilator C#.
            CSharpCompilation compilation = CSharpCompilation.Create(
                "DynamicAssembly",
                new[] { syntaxTree },
                new[] { MetadataReference.CreateFromFile(typeof(object).GetTypeInfo().Assembly.Location) },
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

            // Generujemy kod w postaci asemblaży.
            using var assemblyStream = new MemoryStream();
            using var pdbStream = new MemoryStream();
            EmitResult emitResult = compilation.Emit(assemblyStream, pdbStream);

            if (!emitResult.Success)
            {
                Console.WriteLine("Błąd kompilacji:");
                foreach (var diagnostic in emitResult.Diagnostics)
                {
                    Console.WriteLine(diagnostic);
                }
            }
            else
            {
                // Wczytujemy skompilowany kod.
                assemblyStream.Seek(0, SeekOrigin.Begin);
                Assembly assembly = Assembly.Load(assemblyStream.ToArray());
                Type dynamicMethodType = assembly.GetType("DynamicMethod");

                // Tworzymy instancję skompilowanej klasy.
                object dynamicMethodInstance = Activator.CreateInstance(dynamicMethodType);

                // Wywołujemy metodę z przekazaniem macierzy jako parametru.
                MethodInfo executeMethod = dynamicMethodType.GetMethod("Execute");
                executeMethod.Invoke(dynamicMethodInstance, new object[] { matrix, passes });

                // Wyświetlamy zmodyfikowaną macierz.
                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix.GetLength(1); j++)
                    {
                        Console.Write(passes[i, j] + "\t");
                    }
                    Console.WriteLine();
                }
            }
        }
    }
}