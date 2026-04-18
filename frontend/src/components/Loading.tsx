export const Loading = ({ message = "Loading..." }: { message?: string }) => (
  <div className="status status-loading">{message}</div>
);
