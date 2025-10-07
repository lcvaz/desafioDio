using System;
using System.Collections.Generic;

class Estacionamento{
	private string _placa;
	private readonly List<string> _carros = new List<string>();
	public string Nome { get; set; }
	public string Placa { 
		get { 
			return _placa?.ToUpperInvariant();
		} 
	
		set {
			const string pattern = @"^[A-Za-z]{3}-\d[A-Za-z]\d{2}$";
			var valueToValidate = value ?? string.Empty;
			if (!System.Text.RegularExpressions.Regex.IsMatch(valueToValidate, pattern)){
				throw new System.ArgumentException("Placa inválida. Formato esperado: XXX-0X00");
			}
			_placa = value;
			_carros.Add(_placa.ToUpperInvariant());
		} 
	}

	public void listarCarros(){
		foreach (string carro in _carros){
			Console.WriteLine(carro);
		}
	}

	public void retirarCarro(string placa)
{
    
    if (string.IsNullOrWhiteSpace(placa))
    {
        Console.WriteLine("Placa inválida.");
        return;
    }

    string placaEncontrada = _carros.FirstOrDefault(p => p.Equals(placa, StringComparison.OrdinalIgnoreCase));

    if (placaEncontrada != null)
    {
        _carros.Remove(placaEncontrada);
        Console.WriteLine($"Carro removido: {placaEncontrada}");
    }
    else
    {
        Console.WriteLine($"Placa não encontrada: {placa}");
    }
}


	
}