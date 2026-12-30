using System.Collections;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Avalonia;
using KitButton = AvaloniaControls.Kit.Controls.Button;

namespace AvaloniaControls.Kit.Tests.Documentation;

/// <summary>One public or protected member, with what its XML comment says.</summary>
internal sealed record ApiMember(string Kind, string Name, string Signature, string Type, string Summary, bool IsProtected, bool IsStatic, bool CanWrite, MemberInfo Info);

/// <summary>One exported type of the Kit.</summary>
internal sealed record ApiType(Type Type, string Name, string Summary, string Remarks, IReadOnlyList<ApiMember> Members)
{
    public IEnumerable<ApiMember> Of(string kind) => Members.Where(member => member.Kind == kind);
}

/// <summary>The Kit's public API as the documentation should describe it: reflection for the shape, XML comments for the words.</summary>
internal static class ApiModel
{
    private static readonly Assembly Kit = typeof(KitButton).Assembly;
    private static readonly Dictionary<string, XElement> Comments = new[] { "AvaloniaControls.Kit.xml", "Avalonia.Base.xml", "Avalonia.Controls.xml" }
        .SelectMany(file => XDocument.Load(Path.Combine(AppContext.BaseDirectory, file)).Descendants("member"))
        .DistinctBy(member => member.Attribute("name")!.Value).ToDictionary(member => member.Attribute("name")!.Value);
    private static readonly NullabilityInfoContext Nullability = new();
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<Type, ApiType> Described = [];

    public static IReadOnlyList<ApiType> Types { get; } = Kit.GetExportedTypes()
        .Where(type => !type.IsNested && !type.Name.StartsWith('<') && type.Namespace?.StartsWith("AvaloniaControls.Kit", StringComparison.Ordinal) == true)
        .OrderBy(type => type.Name, StringComparer.OrdinalIgnoreCase)
        .Select(Of).ToArray();

    public static ApiType? Find(string name) => Types.FirstOrDefault(type => type.Name == name);

    /// <summary>A type's name as it is written in C#.</summary>
    public static string NameOf(Type type)
    {
        if (type.IsByRef) return NameOf(type.GetElementType()!);
        if (type.IsArray) return NameOf(type.GetElementType()!) + "[]";
        if (Nullable.GetUnderlyingType(type) is { } inner) return NameOf(inner) + "?";
        if (type.IsGenericParameter) return type.Name;
        if (type.FullName?.StartsWith("System.ValueTuple`", StringComparison.Ordinal) == true)
            return "(" + string.Join(", ", type.GetGenericArguments().Select(NameOf)) + ")";
        var simple = type.FullName switch
        {
            "System.String" => "string", "System.Boolean" => "bool", "System.Int32" => "int", "System.Double" => "double",
            "System.Object" => "object", "System.Void" => "void", "System.Decimal" => "decimal", "System.Int64" => "long",
            "System.Single" => "float", "System.Char" => "char", "System.Byte" => "byte", "System.UInt32" => "uint",
            _ => type.Name,
        };
        if (!type.IsGenericType) return simple;
        var tick = simple.IndexOf('`');
        return (tick < 0 ? simple : simple[..tick]) + "<" + string.Join(", ", type.GetGenericArguments().Select(NameOf)) + ">";
    }

    private static string NameOf(NullabilityInfo info)
    {
        var type = info.Type;
        string name;
        if (type.IsByRef) return NameOf(type);
        if (Nullable.GetUnderlyingType(type) is not null) return NameOf(type);
        if (type.IsArray && info.ElementType is { } element) name = NameOf(element) + "[]";
        else if (type.IsGenericType && type.FullName?.StartsWith("System.ValueTuple`", StringComparison.Ordinal) != true && info.GenericTypeArguments.Length > 0)
        {
            var open = NameOf(type);
            name = open[..open.IndexOf('<')] + "<" + string.Join(", ", info.GenericTypeArguments.Select(NameOf)) + ">";
        }
        else name = NameOf(type);
        return !type.IsValueType && info.ReadState == NullabilityState.Nullable && !name.EndsWith('?') ? name + "?" : name;
    }

    public static string TypeOf(PropertyInfo property) => NameOf(Nullability.Create(property));

    /// <summary>A type with the members it declares, whether it is the Kit's or one the Kit derives from.</summary>
    public static ApiType Of(Type type) => Described.GetOrAdd(type, Describe);

    /// <summary>The members a type declares that a reader should see: overrides are listed where they were introduced.</summary>
    public static IEnumerable<ApiMember> Declared(Type type) => Of(type).Members.Where(member => !IsOverride(member.Info) && !IsGenerated(member.Info) && !IsHidden(member.Info));

    private static bool IsHidden(MemberInfo member) =>
        member.GetCustomAttribute<System.ComponentModel.EditorBrowsableAttribute>()?.State == System.ComponentModel.EditorBrowsableState.Never
        || member.GetCustomAttributes(false).Any(attribute => attribute.GetType().Name is "PrivateApiAttribute" or "UnstableAttribute" or "ObsoleteAttribute");

    /// <summary>What tells a member from another of the same name: overloads differ in their parameters.</summary>
    public static string Key(ApiMember member) => member.Kind + " " + ShortSignature(member);

    /// <summary>A member's name as Microsoft Learn writes it: parameters by type, not by name.</summary>
    public static string ShortSignature(ApiMember member) => member.Info switch
    {
        MethodBase method => $"{(method is MethodInfo info ? method.Name + Generic(info) : Plain(method.DeclaringType!))}({string.Join(", ", method.GetParameters().Select(p => NameOf(Nullability.Create(p))))})",
        PropertyInfo property when property.GetIndexParameters() is { Length: > 0 } index => $"Item[{string.Join(", ", index.Select(p => NameOf(p.ParameterType)))}]",
        _ => member.Name,
    };

    /// <summary>A method or constructor as it is declared.</summary>
    public static string Declaration(ApiMember member)
    {
        var method = (MethodBase)member.Info;
        var access = method.DeclaringType!.IsInterface ? "" : method.IsPublic ? "public " : "protected ";
        var kind = method.IsStatic ? "static " : method.DeclaringType.IsInterface || method is ConstructorInfo ? "" : method.IsAbstract ? "abstract " : method is { IsVirtual: true, IsFinal: false } ? "virtual " : "";
        return access + kind + (method is MethodInfo ? member.Type + " " : "") + member.Signature + ";";
    }

    private static ApiType Describe(Type type)
    {
        const BindingFlags declared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var members = new List<ApiMember>();
        if (type.IsEnum)
        {
            foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Static))
                members.Add(new("Value", field.Name, field.Name, Convert.ToInt64(field.GetRawConstantValue()).ToString(), Text("F:" + type.FullName + "." + field.Name), false, true, false, field));
        }
        else if (!typeof(Delegate).IsAssignableFrom(type))
        {
            foreach (var constructor in type.GetConstructors(declared).Where(c => !c.IsStatic && Visible(c)))
                members.Add(new("Constructor", Plain(type), $"{Plain(type)}({Parameters(constructor)})", "", Text(Id(constructor)), !constructor.IsPublic, false, false, constructor));
            foreach (var field in type.GetFields(declared).Where(f => f.IsPublic || f.IsFamily || f.IsFamilyOrAssembly))
                members.Add(new("Field", field.Name, field.Name, NameOf(Nullability.Create(field)), Text("F:" + FullName(type) + "." + field.Name), !field.IsPublic, field.IsStatic, false, field));
            foreach (var property in type.GetProperties(declared).Where(p => p.GetMethod is { } get && Visible(get)))
            {
                var index = property.GetIndexParameters();
                var name = index.Length == 0 ? property.Name : $"this[{string.Join(", ", index.Select(p => NameOf(p.ParameterType)))}]";
                members.Add(new("Property", property.Name, name, NameOf(Nullability.Create(property)), PropertyText(type, property), !property.GetMethod!.IsPublic, property.GetMethod.IsStatic, property.SetMethod?.IsPublic == true, property));
            }
            foreach (var method in type.GetMethods(declared).Where(m => !m.IsSpecialName && Visible(m) && !m.Name.StartsWith('<')))
                members.Add(new("Method", method.Name, $"{method.Name}{Generic(method)}({Parameters(method)})", NameOf(Nullability.Create(method.ReturnParameter)), Text(Id(method)), !method.IsPublic, method.IsStatic, false, method));
            foreach (var @event in type.GetEvents(declared).Where(e => e.AddMethod is { } add && Visible(add)))
            {
                var handler = @event.EventHandlerType!;
                var data = handler.IsGenericType ? NameOf(handler.GetGenericArguments()[0]) : handler.GetMethod("Invoke")!.GetParameters() is { Length: > 1 } p ? NameOf(p[1].ParameterType) : NameOf(handler);
                members.Add(new("Event", @event.Name, @event.Name, data, Text("E:" + FullName(type) + "." + @event.Name), !@event.AddMethod!.IsPublic, @event.AddMethod.IsStatic, false, @event));
            }
        }
        return new(type, NameOf(type), Text("T:" + FullName(type)), Text("T:" + FullName(type), "remarks"), members);
    }

    /// <summary>What an XML comment says, as Markdown. Follows <c>inheritdoc</c> to the member it repeats.</summary>
    public static string Text(string id, string part = "summary")
    {
        if (!Comments.TryGetValue(id, out var comment)) return "";
        if (comment.Element(part) is { } element) return Markdown(element);
        if (comment.Element("inheritdoc")?.Attribute("cref")?.Value is { } target) return Text(target, part);
        return "";
    }

    /// <summary>A record's positional properties are described by the parameters of its comment.</summary>
    private static string PropertyText(Type type, PropertyInfo property)
    {
        if (Text(Id(property)) is { Length: > 0 } text) return text;
        return Comments.GetValueOrDefault("T:" + FullName(type))?.Elements("param").FirstOrDefault(p => p.Attribute("name")?.Value == property.Name) is { } parameter ? Markdown(parameter) : "";
    }

    /// <summary>Whether a member only fills in what its base type declares and describes.</summary>
    public static bool IsOverride(MemberInfo member) => member switch
    {
        MethodInfo method => method.GetBaseDefinition() != method,
        PropertyInfo { GetMethod: { } get } => get.GetBaseDefinition() != get,
        _ => false,
    };

    /// <summary>Whether the compiler wrote the member for a record.</summary>
    public static bool IsGenerated(MemberInfo member) => member.GetCustomAttribute<System.Runtime.CompilerServices.CompilerGeneratedAttribute>() is not null || member.Name is "Deconstruct" or "EqualityContract" or "PrintMembers";

    public static bool Inherits(string id) => Comments.TryGetValue(id, out var comment) && comment.Element("inheritdoc") is not null;

    private static string Markdown(XElement element)
    {
        var text = new StringBuilder();
        foreach (var node in element.Nodes())
            switch (node)
            {
                case XText plain: text.Append(plain.Value); break;
                case XElement { Name.LocalName: "see" or "seealso" } see:
                    var target = see.Attribute("cref")?.Value ?? see.Attribute("langword")?.Value ?? see.Attribute("href")?.Value ?? see.Value;
                    if (see.Attribute("href") is not null && see.Value.Length > 0) { text.Append(see.Value); break; }
                    text.Append('`').Append(Short(target)).Append('`');
                    break;
                case XElement { Name.LocalName: "paramref" or "typeparamref" } reference: text.Append('`').Append(reference.Attribute("name")?.Value).Append('`'); break;
                case XElement { Name.LocalName: "c" or "code" } code: text.Append('`').Append(code.Value.Trim()).Append('`'); break;
                case XElement { Name.LocalName: "para" } para: text.Append(' ').Append(Markdown(para)).Append(' '); break;
                case XElement other: text.Append(' ').Append(Markdown(other)).Append(' '); break;
            }
        return Regex.Replace(text.ToString(), @"\s+", " ").Trim();
    }

    private static string Short(string cref)
    {
        if (cref.Length < 2 || cref[1] != ':') return cref;
        var name = cref[2..];
        var arguments = name.IndexOf('(');
        if (arguments >= 0) name = name[..arguments];
        var parts = name.Split('.');
        var last = Regex.Replace(parts[^1], "`+[0-9]+", "");
        return cref[0] switch { 'T' => last, 'M' => last + "()", _ => last };
    }

    private static bool Visible(MethodBase method) => method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly;
    private static string Plain(Type type) => type.Name.Split('`')[0];
    private static string FullName(Type type) => type.FullName!.Replace('+', '.');
    private static string Generic(MethodInfo method) => method.IsGenericMethodDefinition ? "<" + string.Join(", ", method.GetGenericArguments().Select(t => t.Name)) + ">" : "";
    private static string Parameters(MethodBase method) => string.Join(", ", method.GetParameters().Select(p => (p.IsOut ? "out " : p.IsDefined(typeof(ParamArrayAttribute)) ? "params " : "") + NameOf(Nullability.Create(p)) + " " + p.Name + Default(p)));
    private static string Default(ParameterInfo parameter) => !parameter.HasDefaultValue ? "" : " = " + parameter.DefaultValue switch
    {
        null => Nullable.GetUnderlyingType(parameter.ParameterType) is null && parameter.ParameterType.IsValueType ? "default" : "null",
        bool flag => flag ? "true" : "false",
        string text => "\"" + text + "\"",
        { } value when parameter.ParameterType.IsEnum => parameter.ParameterType.Name + "." + Enum.GetName(parameter.ParameterType, value),
        { } value => Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture),
    };

    /// <summary>The identifier the compiler writes for a member in the XML file.</summary>
    public static string Id(MemberInfo member)
    {
        if (member is Type itself) return "T:" + FullName(itself);
        var type = FullName(member.DeclaringType!);
        return member switch
        {
            FieldInfo f => $"F:{type}.{f.Name}",
            EventInfo e => $"E:{type}.{e.Name}",
            PropertyInfo p => $"P:{type}.{p.Name.Replace('.', '#')}" + Arguments(p.GetIndexParameters()),
            ConstructorInfo c => $"M:{type}.#ctor" + Arguments(c.GetParameters()),
            MethodInfo m => $"M:{type}.{m.Name.Replace('.', '#')}" + (m.IsGenericMethodDefinition ? "``" + m.GetGenericArguments().Length : "") + Arguments(m.GetParameters()),
            _ => "",
        };
        static string Arguments(ParameterInfo[] parameters) => parameters.Length == 0 ? "" : "(" + string.Join(",", parameters.Select(p => Encode(p.ParameterType))) + ")";
        static string Encode(Type t)
        {
            if (t.IsByRef) return Encode(t.GetElementType()!) + "@";
            if (t.IsArray) return Encode(t.GetElementType()!) + "[]";
            if (t.IsGenericParameter) return (t.DeclaringMethod is null ? "`" : "``") + t.GenericParameterPosition;
            if (!t.IsGenericType) return (t.FullName ?? t.Name).Replace('+', '.');
            var definition = t.GetGenericTypeDefinition().FullName!;
            return Regex.Replace(definition.Replace('+', '.'), "`[0-9]+", "") + "{" + string.Join(",", t.GetGenericArguments().Select(Encode)) + "}";
        }
    }

    /// <summary>The value a property has on a control nobody has touched, as the component pages write it.</summary>
    public static string? DefaultOf(Type owner, string property) => Read(owner, property, Fresh.GetOrAdd(owner, Create));

    /// <summary>The value once the Kit's theme has been applied, which can set its own.</summary>
    public static string? ThemedDefaultOf(Type owner, string property) => Read(owner, property, Themed.GetOrAdd(owner, type =>
    {
        if (Create(type) is not Avalonia.Controls.Control control || control is Avalonia.Controls.Window) return null;
        var window = new Avalonia.Controls.Window { Width = 1000, Height = 800, Content = control };
        window.Show();
        window.UpdateLayout();
        return control;
    }));

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<Type, object?> Fresh = [], Themed = [];

    private static object? Create(Type type)
    {
        if (type.IsAbstract || type.IsGenericTypeDefinition || type.GetConstructor(Type.EmptyTypes) is null) return null;
        try { return Activator.CreateInstance(type); }
        catch (Exception) { return null; }
    }

    private static string? Read(Type owner, string property, object? instance)
    {
        if (instance is null) return null;
        object? value;
        try { value = owner.GetProperties(BindingFlags.Public | BindingFlags.Instance).First(p => p.Name == property).GetValue(instance); }
        catch (Exception) { return null; }
        var culture = System.Globalization.CultureInfo.InvariantCulture;
        return value switch
        {
            null => "null",
            bool flag => flag ? "true" : "false",
            string { Length: 0 } => "empty",
            string text => "\"" + text + "\"",
            double number => double.IsPositiveInfinity(number) ? "∞" : Math.Round(number, 4).ToString(culture),
            TimeSpan time => time == TimeSpan.Zero ? "0" : time < TimeSpan.FromSeconds(1) ? time.TotalMilliseconds.ToString(culture) + " ms" : time < TimeSpan.FromMinutes(1) ? time.TotalSeconds.ToString(culture) + " s" : time.ToString("c", culture),
            Thickness { IsUniform: true } thickness => thickness.Left.ToString(culture),
            CornerRadius { IsUniform: true } radius => radius.TopLeft.ToString(culture),
            Enum or int or decimal or long or Thickness or CornerRadius => Convert.ToString(value, culture),
            ICollection { Count: 0 } => "empty",
            _ => "—",
        };
    }
}
