import { useState } from 'react';
import './AddTrackForm.css';

function AddTrackForm({ onAddTrack, isSubmitting, errorMessage }) {
  const [title, setTitle] = useState('');
  const [artist, setArtist] = useState('');

  async function handleSubmit(event) {
    event.preventDefault();
    if (!title.trim() || !artist.trim() || isSubmitting) {
      return;
    }

    const wasAdded = await onAddTrack(title, artist);
    if (wasAdded) {
      setTitle('');
      setArtist('');
    }
  }

  return (
    <section className="add-track" aria-label="Предложить трек">
      <h2 className="add-track__title">Предложить трек</h2>

      <form className="add-track__form" onSubmit={handleSubmit} noValidate>
        <input
          className="add-track__input"
          type="text"
          placeholder="Название трека"
          value={title}
          onChange={(event) => setTitle(event.target.value)}
          maxLength={80}
          autoComplete="off"
        />
        <input
          className="add-track__input"
          type="text"
          placeholder="Исполнитель"
          value={artist}
          onChange={(event) => setArtist(event.target.value)}
          maxLength={80}
          autoComplete="off"
        />

        {errorMessage && (
          <p className="add-track__error" role="alert">
            {errorMessage}
          </p>
        )}

        <button className="add-track__submit" type="submit" disabled={isSubmitting}>
          {isSubmitting ? 'Добавляем…' : 'Добавить в очередь'}
        </button>
      </form>
    </section>
  );
}

export default AddTrackForm;
