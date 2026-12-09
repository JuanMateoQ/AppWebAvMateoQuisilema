using System.Collections.Generic;
using WebApiPoliMusicRestXMLV4.Models;

namespace WebApiPoliMusicRestXMLV4.Repositories
{
    public interface ISongRepository
    {
        List<Song> GetAll();
        Song GetById(int id);
        Song Create(Song song);
        bool Update(Song song);
        bool Delete(int id);
    }
}
