namespace CurriculumVitae.Data;

public sealed record PortfolioEntry(
    string Title,
    string Period,
    string Description,
    string[] Details,
    string[] Tags);

public static class PortfolioData
{
    public const string Name = "Luís Filipe Costa Brochado";
    public const string Role = "Senior Software Developer";
    public const string SiteUrl = "https://olevezinho.github.io/curriculum-vitae/";
    public const string Headline = "Full-stack engineering · .NET, Angular & cloud";
    public const string Intro = "Full-stack software development with .NET and Angular, distributed systems and cloud-native infrastructure. Passionate about reliable software, continuous delivery and thoughtful engineering.";
    public const string About = "I enjoy cross-platform development, object-oriented programming and continuous delivery. I value clear communication, collaboration and continuous learning.";
    public const string SeoTitle = Name + " | Senior .NET & Angular Software Developer";
    public const string SeoDescription = "Luís Filipe Costa Brochado — Senior Software Developer specialising in full-stack .NET and Angular development, AWS, distributed systems and cloud-native infrastructure.";
    public const string Email = "lfilipecosta3@gmail.com";
    public const string LinkedIn = "https://www.linkedin.com/in/luis-filipe-costa-brochado-62b63bb7/";
    public const string GitHub = "https://github.com/olevezinho";
    public const string Linktree = "https://linktr.ee/luiscostabrochado";

    public static readonly string[] CoreSkills = [".NET", "C#", "Angular", "AWS", "Terraform", "Docker", "Kubernetes", "Kafka", "CI/CD", "Domain-driven design", "Event sourcing", "Test-driven development"];

    public static readonly PortfolioEntry[] Experience =
    [
        new("Fuze Health / LetsGetChecked", "February 2022 – Present",
            "Full-stack development with .NET and Angular, REST APIs and microservices, infrastructure as code with Terraform, CI/CD, legacy code modernisation, DevOps and AI-assisted development workflows.",
            ["Senior Software Developer · January 2025 – Present", "Mid Software Developer · January 2023 – December 2024", "Junior Software Developer · February 2022 – December 2022"],
            [".NET", "Angular", "AWS", "Terraform", "SQL Server", "Docker", "PowerShell", "Jenkins", "Kafka", "GitHub Actions", "Kubernetes", "Helm", "Kiro", "GitHub Copilot", "AI-assisted development"]),
        new("Merkle DACH / Isobar Switzerland", "July 2020 – February 2022",
            "Software development, database administration, automation, REST API and microservices development.",
            ["Junior Software Developer – Consultant"], [".NET", "Azure", "SQL Server", "Docker", "PowerShell"]),
        new("Euronext Technologies", "September 2019 – March 2020",
            "Service workflow management, systems administration, market opening and closure, and service desk support.",
            ["Application Support (Internship)"], ["RHEL", "AWS", "Jenkins", "Kafka", "Nagios", "ELK Stack", "Bash"]),
        new("IZILABS Software", "October 2018 – June 2019",
            "Web service and microservices development, REST APIs, CI/CD, DevOps and test-driven development.",
            ["Automation Internship – Dissertation"], ["C#", "Docker", "Git", "Jenkins", "PowerShell", "Bash"])
    ];

    public static readonly PortfolioEntry[] Education =
    [
        new("UTAD · Master's degree", "2017 – 2019",
            "Computer Science. Thesis: Automated testing pipeline for continuous integration and delivery of software B2B in Agile development.",
            [], []),
        new("UTAD · Bachelor's degree", "2012 – 2017", "Information Technology and Communications.", [], [])
    ];

    public static readonly PortfolioEntry[] AcademicProjects =
    [
        new("Communication Manager · ENGAGE IT UTAD", "2019",
            "Job fair organised by UTAD with CM Vila Real, REGIA DOURO PARK and UTAD Solutions Consulting.",
            [], ["Budgeting", "Planning", "Ownership", "Prioritisation", "Delegation"]),
        new("Summer Internship · YUGOUP Academy", "2018",
            "Internship at REGIA DOURO PARK focused on backend, frontend and mobile software development with C# and JavaScript using Agile and Scrum.",
            [], [".NET Core", "Xamarin", "EF Core", "Node.js", "Git"]),
        new("AI module for yield estimation", "2017",
            "Master's project applying convolutional neural networks to data classification using Python and Docker.",
            [], ["Python", "Docker", "TensorFlow", "Theano", "Keras", "PyTorch"])
    ];

    public static readonly PortfolioEntry[] Volunteering =
    [
        new("Centro Municipal de Voluntariado de Felgueiras", "June 2020 – Present",
            "Project collaboration and cultural activities organisation.",
            ["Volunteer"], []),
        new("UTAD Solutions Consulting", "March 2017 – February 2019",
            "Project collaboration and organisation of academic and entrepreneurial activities.",
            ["External Vice-President · June 2018 – February 2019", "Marketing Director · November 2017 – May 2018", "Volunteer IT Manager · March 2017 – October 2017"], [])
    ];

    public static readonly string[] Languages = ["English", "Spanish", "French"];
    public static readonly string[] Interests = ["Gym", "Karate", "Reading", "Skateboarding", "Travel"];
}
