/** Shows a spinner while loading, an error message on failure, or the children once data is ready. */
export default function LoadState({ loading, error, children }) {
  if (loading) {
    return (
      <div className="py-5 text-center text-muted" role="status">
        <div className="spinner-border spinner-border-sm me-2" aria-hidden="true" />
        Loading…
      </div>
    );
  }

  if (error) {
    return (
      <div className="alert alert-danger my-4" role="alert">
        Could not load content. Check that the API is running on port 5080. ({error.message})
      </div>
    );
  }

  return children;
}
