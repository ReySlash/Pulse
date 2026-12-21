import type { LucideIcon } from "lucide-react";
import { NavLink, useMatch } from "react-router-dom";
import {
  SidebarMenuButton,
  SidebarMenuItem,
} from "../../../components/ui/sidebar";

type NavigationItemProps = {
  label: string;
  to: string;
  icon: LucideIcon;
  end?: boolean;
};

export function NavigationItem({
  label,
  to,
  icon: Icon,
  end = false,
}: NavigationItemProps) {
  const isActive = Boolean(useMatch({ path: to, end }));

  return (
    <SidebarMenuItem>
      <SidebarMenuButton
        isActive={isActive}
        tooltip={label}
        render={<NavLink to={to} end={end} />}
      >
        <Icon aria-hidden="true" />
        <span>{label}</span>
      </SidebarMenuButton>
    </SidebarMenuItem>
  );
}
