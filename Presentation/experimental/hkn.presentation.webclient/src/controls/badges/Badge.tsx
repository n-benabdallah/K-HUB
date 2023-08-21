import React from "react";
import { cva, VariantProps } from "class-variance-authority";

const badgeStyles = cva(
  'bg-blue-100 text-blue-800 mr-2 px-2.5 py-0.5 rounded tracking-tight', 
  {
      variants: {
      },
      defaultVariants: {
      }
  }
);

export interface BadgeProps extends React.HTMLAttributes<HTMLSpanElement>, VariantProps<typeof badgeStyles> { 
  children?: React.ReactNode | React.ReactNode[];
}

export const Badge = React.forwardRef<HTMLSpanElement, BadgeProps>(({
  children,
  className,
  ...props
} : BadgeProps, ref) => {
  return (
      <>
        <span ref={ref} className={badgeStyles({className})} {...props}>
          {children}
        </span>
      </>
  );
});

export default Badge;