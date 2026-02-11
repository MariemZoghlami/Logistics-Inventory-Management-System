export const showNotification = (message, type = 'success') => {
  // Simple alert-based notification (you can replace with toast library later)
  if (type === 'error') {
    console.error(message);
  } else {
    console.log(message);
  }
};

export const getErrorMessage = (error) => {
  if (error.response?.data?.message) {
    return error.response.data.message;
  }
  if (error.response?.data?.errors && Array.isArray(error.response.data.errors)) {
    return error.response.data.errors[0];
  }
  if (error.message) {
    return error.message;
  }
  return 'An error occurred';
};
