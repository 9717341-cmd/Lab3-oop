using System.Globalization;
using System.Xml.Serialization;

namespace Lab3_3.Serialization.Models;

/// <summary>
/// Коло (варіант 4), підготовлене до серіалізації:
/// публічний конструктор без параметрів і публічні властивості з set (потрібно для XML/JSON),
/// атрибут [Serializable] — позначка для механізмів бінарної серіалізації .NET.
/// </summary>
[Serializable]
public class Circle
{
    public Circle()
    {
    }

    public Circle(string fillColor, string contourColor, double radius)
    {
        FillColor = fillColor;
        ContourColor = contourColor;
        Radius = radius;
    }

    public string FillColor { get; set; }
    public string ContourColor { get; set; }
    public double Radius { get; set; }

    public double CalculateArea() => Math.PI * Radius * Radius;

    public double CalculateCircumference() => 2 * Math.PI * Radius;

    /// <summary>Обчислювані значення не серіалізуються.</summary>
    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    public string Info => string.Format(CultureInfo.InvariantCulture,
        "R = {0:0.##}, заповнення = {1}, контур = {2}, S = {3:0.##}, L = {4:0.##}",
        Radius, FillColor, ContourColor, CalculateArea(), CalculateCircumference());

    public override string ToString() => Info;
}
