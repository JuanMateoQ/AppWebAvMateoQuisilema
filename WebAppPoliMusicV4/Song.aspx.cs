using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using WebAppPoliMusicV4.Models;

namespace WebAppPoliMusicV4
{
    public partial class Song : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindData();
                BindDataSet();
                RegisterAsyncTask(new PageAsyncTask(LoadSongsRestXmlAsync));
            }
        }

        private async Task LoadSongsRestXmlAsync()
        {
            string apiSongUrl = ConfigurationManager.AppSettings["ApiSongUrl"];
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));

                    HttpResponseMessage response = await client.GetAsync(apiSongUrl);
                    response.EnsureSuccessStatusCode();

                    string xml = await response.Content.ReadAsStringAsync();
                    XmlSerializer serializer = new XmlSerializer(typeof(List<SongModel>), new XmlRootAttribute("ArrayOfSong"));
                    using (StringReader reader = new StringReader(xml))
                    {
                        List<SongModel> songs = (List<SongModel>)serializer.Deserialize(reader);
                        gridViewSongRestXml.DataSource = songs;
                        gridViewSongRestXml.DataBind();
                    }
                }
                catch (Exception ex)
                {
                    string safeMessage = HttpUtility.JavaScriptStringEncode("Error: " + ex.Message);
                    ClientScript.RegisterStartupScript(GetType(), "RestXmlError", "alert('" + safeMessage + "');", true);
                }
            }
        }

        private void BindData()
        {
            ServiceReferenceSong.Song[] songs = new ServiceReferenceSong.WebServiceSongSoapClient().Read();
            if (songs != null && songs.Length > 0)
            {
                gridViewSong.DataSource = songs;
                gridViewSong.DataBind();
            }
        }

        private void BindDataSet()
        {
            DataTable dtSong = new ServiceReferenceSong.WebServiceSongSoapClient().ReadDataSet().Tables[0];
            if (dtSong != null && dtSong.Rows.Count > 0)
            {
                gridViewSong1.DataSource = dtSong;
                gridViewSong1.DataBind();
            }
        }
    }
}
