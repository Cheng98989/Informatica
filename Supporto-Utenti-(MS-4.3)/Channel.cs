using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;

namespace Supporto_Utenti__MS_4._3_
{
    public class Channel: IDisposable
    {
        #region STATIC
        public static TimeSpan MaxVideoDuration { get; } =
            TimeSpan.FromMinutes(15);

        public static DateTime MinCreationDate { get; } =
            new DateTime(2003, 4, 1);
        public static bool IsValidCreationDate(DateTime date)
        {
            return date >= MinCreationDate;
        }
        public static bool IsValidAdmitedVideoDuration(TimeSpan duration)
        {
            return duration > TimeSpan.Zero &&
                   duration <= MaxVideoDuration;
        }
        private static List<string> _takenIds = new List<string>() { };
        public static bool IsValidName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return false;
            foreach (var c in name)
                if (!char.IsLetterOrDigit(c))
                    return false;
            if (_takenIds.Contains(name))
                return false;
            return true;
        }


        
        #endregion
        private string _name;
        public string Name => _name;

        public enum Generi
        {
            Attualità,
            Tecnologia,
            Musica,
        }
        public Generi Genere { get; set; }

        private TimeSpan _admitedVideoDuration;
        public TimeSpan AdmitedDuration
        {
            get { return _admitedVideoDuration; }
            set
            {
                if (!Channel.IsValidAdmitedVideoDuration(value))
                    throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Invalid admited video duration."
                );
                _admitedVideoDuration = value;
            }
        }

        private DateTime _creationDate;
        public DateTime CreationDate
        {
            get { return _creationDate; }
            set
            {
                if (!Channel.IsValidCreationDate(value))
                    throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Invalid channel creation date."
                );
                _creationDate = value;
            }
        }
        #region IDISPOSABLE
        private bool disposed;
        public void Dispose()
        {
            Dispose(true);

        }
        protected void Dispose(bool disposing)
        {
            if (!disposed)
            {
                disposed = true;
                if (disposing)
                {
                    _takenIds.Remove(_name);
                }
            }
        }
        ~Channel()
        {
            Dispose(false);
        }

        #endregion

        public Channel(string name,
            Generi genere,
            TimeSpan durata,
            DateTime creazione)
        {
            if(!IsValidName(name))
                throw new ArgumentException(
                    nameof(name),
                    "Invalid name.");

        }

    }
}
