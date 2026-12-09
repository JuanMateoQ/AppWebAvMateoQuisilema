using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;

namespace WebAppPoliMusicV4.Models
{
    [XmlRoot("Song")]
    [XmlType("Song")]
    public class SongModel
    {
        [XmlElement("IdSong")]
        public int IdSong { get; set; }

        [Required(ErrorMessage = "SongName is required.")]
        [StringLength(50, ErrorMessage = "SongName cannot exceed 50 characters.")]
        [XmlElement("SongName")]
        public string SongName { get; set; }

        [Required(ErrorMessage = "SongPath is required.")]
        [StringLength(255, ErrorMessage = "SongPath cannot exceed 255 characters.")]
        [XmlElement("SongPath")]
        public string SongPath { get; set; }

        [XmlElement("Plays", IsNullable = true)]
        public int? Plays { get; set; }
    }
}