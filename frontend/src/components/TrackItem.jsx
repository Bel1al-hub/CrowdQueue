import { useState } from 'react';
import './TrackItem.css';

function TrackItem({ track, rank, isOwn, onVote, onDelete }) {
  const [isConfirmingDelete, setIsConfirmingDelete] = useState(false);

  const rankLabel = String(rank).padStart(2, '0');
  const cardClassName = `track-item${track.isTop ? ' track-item--top' : ''}`;

  return (
    <li className={cardClassName}>
      <span className="track-item__rank" aria-hidden="true">
        {rankLabel}
      </span>

      <div className="track-item__body">
        <div className="track-item__heading">
          {track.isTop && (
            <span className="track-item__crown" aria-label="Лидер очереди" title="Лидер очереди">
              ♛
            </span>
          )}
          <span className="track-item__title">{track.title}</span>
        </div>
        <span className="track-item__artist">{track.artist}</span>
        <span className="track-item__meta">добавил(а) {track.addedBy}</span>
      </div>

      <div className="track-item__votes">
        <button
          type="button"
          className={`track-item__vote-btn track-item__vote-btn--up${
            track.myVote === 1 ? ' track-item__vote-btn--active' : ''
          }`}
          onClick={() => onVote(track.id, 1)}
          aria-pressed={track.myVote === 1}
          aria-label="Голосовать за трек"
        >
          ▲
        </button>
        <span className="track-item__score">{track.score}</span>
        <button
          type="button"
          className={`track-item__vote-btn track-item__vote-btn--down${
            track.myVote === -1 ? ' track-item__vote-btn--active' : ''
          }`}
          onClick={() => onVote(track.id, -1)}
          aria-pressed={track.myVote === -1}
          aria-label="Голосовать против трека"
        >
          ▼
        </button>
      </div>

      <div className="track-item__owner-actions">
        {isOwn &&
          (isConfirmingDelete ? (
            <div className="track-item__confirm">
              <button
                type="button"
                className="track-item__confirm-btn"
                onClick={() => onDelete(track.id)}
              >
                Удалить
              </button>
              <button
                type="button"
                className="track-item__cancel-btn"
                onClick={() => setIsConfirmingDelete(false)}
              >
                Отмена
              </button>
            </div>
          ) : (
            <button
              type="button"
              className="track-item__delete-btn"
              onClick={() => setIsConfirmingDelete(true)}
              aria-label="Удалить трек"
              title="Удалить трек"
            >
              ✕
            </button>
          ))}
      </div>
    </li>
  );
}

export default TrackItem;
