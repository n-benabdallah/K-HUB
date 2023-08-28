import React from "react";
import { cva, VariantProps } from "class-variance-authority";

const avatarStyles = cva(
  'relative overflow-hidden rounded-full', 
  {
      variants: {
      },
      defaultVariants: {
      }
  }
);

export interface AvatarProps extends React.HTMLAttributes<HTMLDivElement>, VariantProps<typeof avatarStyles> { 
  children?: React.ReactNode | React.ReactNode[];
}

export const Avatar = React.forwardRef<HTMLDivElement, AvatarProps>(({
  children,
  className,
  ...props
} : AvatarProps, ref) => {
  return (
      <>
        <div ref={ref} className={avatarStyles({className})} {...props}>
            {children}
        </div>
      </>
  );
});

export default Avatar;