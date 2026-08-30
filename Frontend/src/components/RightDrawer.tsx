import React from "react";

export default function RightDrawer({
  open,
  onClose,
  children,
  title,
}: {
  open: boolean;
  onClose: () => void;
  children: React.ReactNode;
  title?: string;
}) {
  if (!open) return null;
  return (
    <div>
      <div className="drawer-backdrop" onClick={onClose} />
      <aside className="drawer">
        <div className="drawer-header">
          <h3>{title}</h3>
          <button className="delete" onClick={onClose} aria-label="close" />
        </div>
        <div className="drawer-body">{children}</div>
      </aside>
    </div>
  );
}
