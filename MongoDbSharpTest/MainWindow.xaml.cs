using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace MongoDbSharpTest
{
    public partial class MainWindow : Window
    {
        private IMongoCollection<BsonDocument> jasenet;
        private IMongoCollection<BsonDocument> tapahtumat;
        private IMongoCollection<BsonDocument> ilmoittautumiset;

        public MainWindow()
        {
            InitializeComponent();
            YhdistaMongoDB();
            LataaJasenet();
            LataaTapahtumat();
            LataaIlmoittautumiset();
        }

        private void YhdistaMongoDB()
        {
            var client = new MongoClient("mongodb://localhost:27017");
            var database = client.GetDatabase("Jasenrekisteri");
            jasenet = database.GetCollection<BsonDocument>("jasenet");
            tapahtumat = database.GetCollection<BsonDocument>("tapahtumat");
            ilmoittautumiset = database.GetCollection<BsonDocument>("ilmoittautumiset");
        }

        // --- JÄSENET ---
        private void LataaJasenet()
        {
            var lista = jasenet.Find(new BsonDocument()).ToList();

            var data = lista.Select(jasen => new
            {
                Id = jasen["_id"].ToString(),
                Etunimi = jasen.GetValue("Etunimi", "").AsString,
                Sukunimi = jasen.GetValue("Sukunimi", "").AsString,
                Osoite = jasen.GetValue("Osoite", "").AsString,
                Postinumero = jasen.GetValue("Postinumero", "").AsString,
                Puhelin = jasen.GetValue("Puhelin", "").AsString,
                Sahkoposti = jasen.GetValue("Sahkoposti", "").AsString,
                JasenyydenAlku = jasen.GetValue("JasenyydenAlku", "").AsString
            }).ToList();

            dgJasenet.ItemsSource = data;
            dgJasenetTapahtuma.ItemsSource = data;
        }

        private void btnLisaa_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEtunimi.Text) || string.IsNullOrWhiteSpace(txtSukunimi.Text))
            {
                MessageBox.Show("Etunimi ja sukunimi ovat pakollisia.");
                return;
            }

            var jasen = new BsonDocument
            {
                { "Etunimi", txtEtunimi.Text },
                { "Sukunimi", txtSukunimi.Text },
                { "Osoite", txtOsoite.Text },
                { "Postinumero", txtPostinumero.Text },
                { "Puhelin", txtPuhelin.Text },
                { "Sahkoposti", txtSahkoposti.Text },
                { "JasenyydenAlku", txtJasenyydenAlku.Text }
            };

            jasenet.InsertOne(jasen);
            LataaJasenet();
        }

        private void btnPoista_Click(object sender, RoutedEventArgs e)
        {
            if (dgJasenet.SelectedItem == null) return;

            dynamic valittuJasen = dgJasenet.SelectedItem;
            var filter = Builders<BsonDocument>.Filter.Eq("_id", new ObjectId(valittuJasen.Id));
            jasenet.DeleteOne(filter);

            LataaJasenet();
            LataaIlmoittautumiset();
        }

        private void btnPaivita_Click(object sender, RoutedEventArgs e)
        {
            if (dgJasenet.SelectedItem == null) return;

            dynamic valittuJasen = dgJasenet.SelectedItem;
            var filter = Builders<BsonDocument>.Filter.Eq("_id", new ObjectId(valittuJasen.Id));

            var update = Builders<BsonDocument>.Update
                .Set("Etunimi", txtEtunimi.Text)
                .Set("Sukunimi", txtSukunimi.Text)
                .Set("Osoite", txtOsoite.Text)
                .Set("Postinumero", txtPostinumero.Text)
                .Set("Puhelin", txtPuhelin.Text)
                .Set("Sahkoposti", txtSahkoposti.Text)
                .Set("JasenyydenAlku", txtJasenyydenAlku.Text);

            jasenet.UpdateOne(filter, update);
            LataaJasenet();
            LataaIlmoittautumiset();
        }

        private void dgJasenet_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgJasenet.SelectedItem == null) return;

            dynamic valittu = dgJasenet.SelectedItem;
            txtEtunimi.Text = valittu.Etunimi;
            txtSukunimi.Text = valittu.Sukunimi;
            txtOsoite.Text = valittu.Osoite;
            txtPostinumero.Text = valittu.Postinumero;
            txtPuhelin.Text = valittu.Puhelin;
            txtSahkoposti.Text = valittu.Sahkoposti;
            txtJasenyydenAlku.Text = valittu.JasenyydenAlku;
        }

        // --- TAPAHTUMAT ---
        private void LataaTapahtumat()
        {
            var lista = tapahtumat.Find(new BsonDocument()).ToList();

            dgTapahtumat.ItemsSource = lista.Select(t => new
            {
                Id = t["_id"].ToString(),
                Nimi = t.GetValue("Nimi", "").AsString,
                Paivamaara = t.GetValue("Paivamaara", "").AsString,
                Paikka = t.GetValue("Paikka", "").AsString
            }).ToList();
        }

        private void btnLisaaTapahtuma_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNimi.Text))
            {
                MessageBox.Show("Tapahtuman nimi on pakollinen.");
                return;
            }

            var tapahtuma = new BsonDocument
            {
                { "Nimi", txtNimi.Text },
                { "Paivamaara", txtPaivamaara.Text },
                { "Paikka", txtPaikka.Text }
            };

            tapahtumat.InsertOne(tapahtuma);
            LataaTapahtumat();
        }

        private void btnPoistaTapahtuma_Click(object sender, RoutedEventArgs e)
        {
            if (dgTapahtumat.SelectedItem == null) return;

            dynamic valittu = dgTapahtumat.SelectedItem;
            var filter = Builders<BsonDocument>.Filter.Eq("_id", new ObjectId(valittu.Id));
            tapahtumat.DeleteOne(filter);

            LataaTapahtumat();
            LataaIlmoittautumiset();
        }

        private void dgTapahtumat_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgTapahtumat.SelectedItem == null) return;

            dynamic valittu = dgTapahtumat.SelectedItem;
            txtNimi.Text = valittu.Nimi;
            txtPaivamaara.Text = valittu.Paivamaara;
            txtPaikka.Text = valittu.Paikka;
        }

        // --- ILMOITTAUTUMISET ---
        private void LataaIlmoittautumiset()
        {
            var lista = ilmoittautumiset.Find(new BsonDocument()).ToList();

            var view = lista.Select(ilmo =>
            {
                var jasenId = ilmo["JasenId"].AsObjectId;
                var tapahtumaId = ilmo["TapahtumaId"].AsObjectId;

                var jasen = jasenet.Find(Builders<BsonDocument>.Filter.Eq("_id", jasenId)).FirstOrDefault();
                var tapahtuma = tapahtumat.Find(Builders<BsonDocument>.Filter.Eq("_id", tapahtumaId)).FirstOrDefault();

                return new
                {
                    Id = ilmo["_id"].ToString(),
                    Jasen = jasen != null ? $"{jasen.GetValue("Etunimi", "")} {jasen.GetValue("Sukunimi", "")}" : "Tuntematon",
                    Tapahtuma = tapahtuma != null ? tapahtuma.GetValue("Nimi", "").AsString : "Tuntematon",
                    Ilmoittautumispaiva = ilmo.Contains("Ilmoittautumispaiva") && ilmo["Ilmoittautumispaiva"].IsValidDateTime
                        ? ilmo["Ilmoittautumispaiva"].ToLocalTime().ToString("yyyy-MM-dd HH:mm")
                        : ""
                };
            }).ToList();

            dgIlmoittautumiset.ItemsSource = view;
        }

        // --- ILMOITTAUTUMINEN ---
        private void btnIlmoittaudu_Click(object sender, RoutedEventArgs e)
        {
            dynamic valittuJasen = dgJasenetTapahtuma.SelectedItem ?? dgJasenet.SelectedItem;
            dynamic valittuTapahtuma = dgTapahtumat.SelectedItem;

            if (valittuJasen == null || valittuTapahtuma == null)
            {
                MessageBox.Show("Valitse ensin jäsen ja tapahtuma!");
                return;
            }

            // Tarkistetaan tuplat
            var filter = Builders<BsonDocument>.Filter.And(
                Builders<BsonDocument>.Filter.Eq("JasenId", new ObjectId(valittuJasen.Id)),
                Builders<BsonDocument>.Filter.Eq("TapahtumaId", new ObjectId(valittuTapahtuma.Id))
            );

            if (ilmoittautumiset.Find(filter).Any())
            {
                MessageBox.Show("Jäsen on jo ilmoittautunut tähän tapahtumaan!");
                return;
            }

            var ilmo = new BsonDocument
            {
                { "JasenId", new ObjectId(valittuJasen.Id) },
                { "TapahtumaId", new ObjectId(valittuTapahtuma.Id) },
                { "Ilmoittautumispaiva", DateTime.Now }
            };

            ilmoittautumiset.InsertOne(ilmo);

            MessageBox.Show("Ilmoittautuminen tallennettu!");
            LataaIlmoittautumiset();
        }
    }
}
