import React, { useEffect, useState } from 'react';
import { getInterests } from '../../services/clubsService';
import '../../css/ClubInterestsField.css';

export default function ClubInterestsField({
  value = [],
  onChange,
  disabled = false,
}) {
  const [interests, setInterests] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    let active = true;

    const loadInterests = async () => {
      try {
        const data = await getInterests();

        if (active) {
          setInterests(data || []);
        }
      } catch (err) {
        if (active) {
          setError(err.message);
        }
      } finally {
        if (active) {
          setLoading(false);
        }
      }
    };

    loadInterests();

    return () => {
      active = false;
    };
  }, []);

  const toggleInterest = id => {
    const interestId = Number(id);

    onChange(
      value.includes(interestId)
        ? value.filter(item => item !== interestId)
        : [...value, interestId]
    );
  };

  return (
    <div className="gm-form-field">
      <span className="gm-field-label">
        Інтереси клубу <span className="gm-required">*</span>
      </span>

      <p className="gm-form-hint">
        Оберіть інтереси, за якими користувачі зможуть
        знаходити вашу спільноту.
      </p>

      {loading && <p>Завантаження інтересів...</p>}

      {error && (
        <p className="clubs-form-error" role="alert">
          {error}
        </p>
      )}

      {!loading && !error && (
        <div className="club-interest-options">
          {interests.map(interest => {
            const selected = value.includes(Number(interest.id));

            return (
              <button
                key={interest.id}
                type="button"
                disabled={disabled}
                aria-pressed={selected}
                className={`club-interest-option ${
                  selected ? 'selected' : ''
                }`}
                onClick={() => toggleInterest(interest.id)}
              >
                {interest.name}
              </button>
            );
          })}
        </div>
      )}

      <span className="gm-form-hint">
        Обрано інтересів: {value.length}
      </span>
    </div>
  );
}