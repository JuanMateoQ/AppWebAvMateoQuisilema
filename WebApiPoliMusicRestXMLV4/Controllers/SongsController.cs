using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using System.Web.Http.Description;
using WebApiPoliMusicRestXMLV4.Models;
using WebApiPoliMusicRestXMLV4.Repositories;

namespace WebApiPoliMusicRestXMLV4.Controllers
{
    [RoutePrefix("api/songs")]
    public class SongsController : ApiController
    {
        private readonly ISongRepository _songRepository;

        public SongsController()
            : this(new SongRepository())
        {
        }

        public SongsController(ISongRepository songRepository)
        {
            _songRepository = songRepository;
        }

        // GET: api/songs
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(List<Song>))]
        public IHttpActionResult GetAll()
        {
            List<Song> songs = _songRepository.GetAll();
            return Ok(songs);
        }

        // GET: api/songs/5
        [HttpGet]
        [Route("{id:int}", Name = "GetSongById")]
        [ResponseType(typeof(Song))]
        public IHttpActionResult GetById(int id)
        {
            Song song = _songRepository.GetById(id);
            if (song == null)
            {
                return NotFound();
            }

            return Ok(song);
        }

        // POST: api/songs
        [HttpPost]
        [Route("")]
        [ResponseType(typeof(Song))]
        public IHttpActionResult Create([FromBody] Song song)
        {
            if (song == null)
            {
                return BadRequest("The XML payload for Song is required.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            Song createdSong = _songRepository.Create(song);
            return CreatedAtRoute("GetSongById", new { id = createdSong.IdSong }, createdSong);
        }

        // PUT: api/songs/5
        [HttpPut]
        [Route("{id:int}")]
        [ResponseType(typeof(Song))]
        public IHttpActionResult Update(int id, [FromBody] Song song)
        {
            if (song == null)
            {
                return BadRequest("The XML payload for Song is required.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            song.IdSong = id;
            bool updated = _songRepository.Update(song);
            if (!updated)
            {
                return NotFound();
            }

            return Ok(song);
        }

        // DELETE: api/songs/5
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            bool deleted = _songRepository.Delete(id);
            if (!deleted)
            {
                return NotFound();
            }

            return StatusCode(HttpStatusCode.NoContent);
        }
    }
}
