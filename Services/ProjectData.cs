

public class ProjectData
{
    /// <summary>
    /// Name of project
    /// </summary>
    public string Name { get; set; }
    /// <summary>
    /// URL to repository
    /// </summary>
    public string LinkToRepo { get; set; }

    /// <summary>
    /// Primary language for project
    /// </summary>
    public string PrimaryLanguage { get; set; }
    /// <summary>
    /// List of languages in project with count of line number
    /// </summary>
    public List<Language> Languages { get; set; }
    /// <summary>
    /// One line description from Github
    /// </summary>
    public string DescriptionSentence { get; set; }
    /// <summary>
    /// One line summary of project from LLM
    /// </summary>
    public string DescriptionAISentence { get; set; }
    /// <summary>
    /// Paragraph summary of project from LLM
    /// </summary>
    public string DescriptionAIParagraph { get; set; }
    /// <summary>
    /// Project creation date
    /// </summary>
    public DateTime CreatedDate { get; set; }
    /// <summary>
    /// Last time the project was updated
    /// </summary>
    public DateTime UpdatedDate { get; set; }
    /// <summary>
    /// List of statistics provided by Github for project
    /// </summary>
    public List<Statistic> Stats { get; set; }
    public string ReadMeContent { get; set; }

}


public class Language
{
    public string LanguageName { get; set; }
    public int LineCount { get; set; }
}

public class Statistic
{
    public string Identifier { get; set; }
    public int Value { get; set; }
}