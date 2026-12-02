using System;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace MiniTienda.Controllers
{
public class TasaCambio
{
	private static readonly Lazy<TasaCambio> instancia = new Lazy<TasaCambio>(() => new TasaCambio());
	private const string ApiKey = "824e39c882d32f2cf0df2a59"; // Esta es mi clave del api, es gratis, pero solo tiene 15000 llamadas, no la usen :V

	private float tasaConversion;
	private DateTime fechaActualizacion;
	private readonly string archivoTasa = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "tasaCambio.dat");
	private readonly string legacyArchivoTasa = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tasaCambio.dat");

	/// <summary>
	/// Constructor privado que inicializa la tasa de cambio desde un archivo si existe.
	/// Si no existe el archivo, la tasa se inicializa en 0 y la fecha en la fecha mínima.
	/// </summary>
	/// 
	private TasaCambio()
	{
		string pathToRead = File.Exists(archivoTasa) ? archivoTasa : (File.Exists(legacyArchivoTasa) ? legacyArchivoTasa : string.Empty);

		if (!string.IsNullOrEmpty(pathToRead))
		{
			string[] datos = File.ReadAllLines(pathToRead);
			if (datos.Length >= 2 &&
				(float.TryParse(datos[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float tasa) || float.TryParse(datos[0], out tasa)) &&
				DateTime.TryParse(datos[1], out DateTime fecha))
			{
				tasaConversion = tasa;
				fechaActualizacion = fecha;
			}
			else
			{
				tasaConversion = 0f;
				fechaActualizacion = DateTime.MinValue;
			}
		}
		else
		{
			tasaConversion = 0f;
			fechaActualizacion = DateTime.MinValue;
		}
	}

	/// <summary>
	/// Obtiene la única instancia de la clase (Singleton).
	/// Se asegura de que solo haya una instancia de la clase en todo el programa.
	/// </summary>
	public static TasaCambio Instancia => instancia.Value;

	/// <summary>
	/// Obtiene o establece la tasa de conversión. 
	/// La tasa también actualiza la fecha de la última modificación.
	/// </summary>
	public float TasaConversion
	{
		get => tasaConversion;
		private set
		{
			tasaConversion = value;
			fechaActualizacion = DateTime.Now;
		}
	}

	/// <summary>
	/// Obtiene la fecha de la última actualización de la tasa de conversión.
	/// </summary>
	public DateTime FechaActualizacion => fechaActualizacion;

	/// <summary>
	/// Obtiene la fecha de la última actualización de la tasa de conversión.
	/// Este método proporciona un acceso explícito a la fecha de actualización.
	/// </summary>
	/// <returns>La fecha en que la tasa fue actualizada por última vez.</returns>
	public DateTime GetFechaActualizacion()
	{
		return fechaActualizacion;
	}

	/// <summary>
	/// Actualiza la tasa de cambio desde una API externa.
	/// Guarda la nueva tasa de cambio y la fecha de actualización en un archivo externo.
	/// </summary>
	/// <returns>Un valor booleano que indica si la actualización fue exitosa.</returns>
	public async Task<bool> ActualizarTasaDesdeAPIAsync()
	{
		string url = $"https://v6.exchangerate-api.com/v6/{ApiKey}/latest/USD";

		try
		{
			using HttpClient client = new HttpClient();
			string response = await client.GetStringAsync(url);

			JObject json = JObject.Parse(response);
			JToken? vesToken = json["conversion_rates"]?["VES"];
			if (vesToken == null)
				return false;

			float nuevaTasa = vesToken.Value<float>();
			if (nuevaTasa <= 0f)
				return false;

			TasaConversion = nuevaTasa;
			GuardarTasaEnArchivo();
			return true;
		}
		catch
		{
			return false;
		}
	}

	/// <summary>
	/// Establece manualmente una nueva tasa de conversión.
	/// La tasa se guarda en un archivo junto con la fecha de actualización.
	/// </summary>
	/// <param name="nuevaTasa">La nueva tasa de conversión a establecer.</param>
	public void EstablecerTasaManual(float nuevaTasa)
	{
		TasaConversion = nuevaTasa;
		GuardarTasaEnArchivo();
	}

	/// <summary>
	/// Guarda la tasa de conversión y la fecha de actualización en un archivo de texto.
	/// Esto permite persistir la tasa en caso de que no haya conexión a Internet en el futuro.
	/// </summary>
	private void GuardarTasaEnArchivo()
	{
		string? dir = Path.GetDirectoryName(archivoTasa);
		if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
		{
			Directory.CreateDirectory(dir);
		}

		File.WriteAllLines(archivoTasa, new string[]
		{
			tasaConversion.ToString(CultureInfo.InvariantCulture),
			fechaActualizacion.ToString("o") // Formato ISO 8601 para la fecha
        });
	}

	/// <summary>
	/// Obtiene el valor actual de la tasa de conversión sin realizar ninguna actualización.
	/// </summary>
	/// <returns>El valor actual de la tasa de conversión.</returns>
	public float GetTasa()
	{
		return TasaConversion;
	}
}
}
