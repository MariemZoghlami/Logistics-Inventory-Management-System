import React, { useState } from 'react';

export function Notification({ message, type = 'success', onClose }) {
  const bgColor = type === 'error' ? 'bg-red-100' : type === 'warning' ? 'bg-yellow-100' : 'bg-green-100';
  const borderColor = type === 'error' ? 'border-red-400' : type === 'warning' ? 'border-yellow-400' : 'border-green-400';
  const textColor = type === 'error' ? 'text-red-700' : type === 'warning' ? 'text-yellow-700' : 'text-green-700';

  return (
    <div className={`${bgColor} ${borderColor} ${textColor} px-4 py-3 rounded border relative`} role="alert">
      <span className="block sm:inline">{message}</span>
      <button
        type="button"
        onClick={onClose}
        className="absolute top-0 bottom-0 right-0 px-4 py-3"
      >
        <span className="text-2xl">&times;</span>
      </button>
    </div>
  );
}

export function useNotification() {
  const [notifications, setNotifications] = useState([]);

  const addNotification = (message, type = 'success', duration = 4000) => {
    const id = Math.random();
    setNotifications(prev => [...prev, { id, message, type }]);

    setTimeout(() => {
      removeNotification(id);
    }, duration);
  };

  const removeNotification = (id) => {
    setNotifications(prev => prev.filter(n => n.id !== id));
  };

  return { notifications, addNotification, removeNotification };
}
