namespace EjerciciosDotNetCSharp.Ejercicios;

/// <summary>Un nivel del menú con sus ejercicios.</summary>
public record Categoria(string Nombre, IReadOnlyList<IEjercicio> Ejercicios);

/// <summary>
/// Arma el menú buscando por reflexión (ver ejercicio 29) las clases que implementan
/// IEjercicio. El nivel sale del espacio de nombres y el orden, del nombre de la clase
/// (E01, E02...), así que un ejercicio nuevo aparece sin registrarlo en ningún sitio.
/// </summary>
public static class Catalogo
{
    private static readonly (string Espacio, string Nombre)[] Niveles =
    [
        ("Basico", "Básico"),
        ("Intermedio", "Intermedio"),
        ("Avanzado", "Avanzado"),
    ];

    /// <summary>Todas las clases de ejercicio del proyecto.</summary>
    public static IEnumerable<Type> Tipos() =>
        typeof(IEjercicio).Assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && typeof(IEjercicio).IsAssignableFrom(t));

    /// <summary>Los ejercicios agrupados por nivel, en orden de dificultad.</summary>
    public static IReadOnlyList<Categoria> Categorias() =>
    [
        .. Niveles.Select(nivel => new Categoria(nivel.Nombre,
        [
            .. Tipos()
                .Where(t => t.Namespace == $"{typeof(Catalogo).Namespace}.{nivel.Espacio}")
                .OrderBy(t => t.Name, StringComparer.Ordinal)
                .Select(t => (IEjercicio)Activator.CreateInstance(t)!),
        ])),
    ];
}
