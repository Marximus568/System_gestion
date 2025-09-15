/*
Ejercicio en C#: Gestión de estudiantes
 Diseña un programa en C# que gestione un grupo de estudiantes y sus calificaciones. El programa
 debe:
 • Definir al menos un método que reciba un arreglo de enteros con notas y retorne el promedio.
 • Usar arrays para guardar las notas de los estudiantes.
 • Utilizar una lista (List) para almacenar los nombres de los estudiantes.
 • Relacionar cada estudiante con sus notas mediante un diccionario (Dictionary).
 • Construir un reporte en texto con los resultados usando String o StringBuilder.
 • Mostrar la fecha actual y calcular cuántos días faltan para el fin del semestre usando DateTime y
 TimeSpan.
 • Manejar errores con bloques try, catch y finally.
 Salida esperada: -Listado de estudiantes. -Promedio de cada estudiante. - Fecha actual y días
 restantes hasta el fin del semestre. - Mensajes de error en caso de intentos inválidos
*/


Console.WriteLine("WELCOME TO APP");
Console.WriteLine("To continue you will have many options for gestion the information that you need.");

//List for students
var students = new List<string>();
//Method for prom
int Prom(int[] notes)
{
    int sum = 0;
    for (int i = 0; i < notes.Length; i++)
    {
        sum += notes[i];
    }
    return sum / notes.Length;
}
//Dictionary for students and yours notes
var studentNotes = new Dictionary<string, int[]>();

//Initializer for do while
bool initializer = true;
do
{
    try
    {
        Console.WriteLine("Please, select one option:");
        Console.WriteLine("1. How many students you wish for add");
        Console.WriteLine("2. Adding note for students");
        Console.WriteLine("3. Calculate prom for studiant");
        int options = Convert.ToInt32(Console.ReadLine());

        switch (options)
        {
            case 1:
                {
                    try
                    {
                        Console.WriteLine("The 1 option was chosen");
                        Console.WriteLine("How many are students?");
                        int numberAdd = Convert.ToInt32(Console.ReadLine());
                        if (numberAdd >= 1)
                        {
                            for (int i = 1; i <= numberAdd; i++)
                            {
                                Console.WriteLine("Name of student: ");
                                string? name = Console.ReadLine();
                                students.Add(name);
                                studentNotes.Add(name, new int[] { });
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error is {ex.Message}");
                    }
                }
                break;
            case 2:
                {
                    Console.WriteLine("The 2 option was chosen");
                    try {
                        Console.WriteLine("Name of student");
                        string? name = Console.ReadLine();

                        Console.WriteLine("Enter the amount of notes: ");
                        int number = Convert.ToInt32(Console.ReadLine());
                        var notes = new int[number];
                        for (int i = 1; i <= number; i++)
                        {
                            Console.WriteLine($"Enter the note {i}: ");
                            int note = Convert.ToInt32(Console.ReadLine());
                            //For arrays
                            notes[i - 1] = note;
                            //For dictionary
                            if (studentNotes.ContainsKey(name))
                            {
                                studentNotes[name] = notes;

                            }
                            else
                            {
                                Console.WriteLine("Student not found.");
                            }

                        }

                        Console.WriteLine($"The students is {name} and your notes are {string.Join(", ", studentNotes[name])}");
                        
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error is {ex.Message}");
                    }


                }
                break;
            default:
                {
                    Console.WriteLine("Invalid option, please try again.");
                    break;

                }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error has ocurred, please try again. Error is {ex.Message}");
    }
    finally
    {
        Console.WriteLine("Thank you for using our app.");
    }

} while (initializer);