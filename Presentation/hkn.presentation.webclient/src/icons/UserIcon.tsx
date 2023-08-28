import React from "react";
import { cva, VariantProps } from "class-variance-authority";

const iconStyles = cva(
  'absolute', 
  {
      variants: {
      },
      defaultVariants: {
      }
  }
);

export interface IconProps extends React.SVGAttributes<SVGElement>, VariantProps<typeof iconStyles> { 
}

export const UserIcon = React.forwardRef<SVGSVGElement, IconProps>(({
  className,
  ...props
} : IconProps, ref) => {
  return (
      <>
        <svg ref={ref} className={iconStyles({className})} fill="currentColor" viewBox="0 0 20 20" xmlns="http://www.w3.org/2000/svg" {...props}>
          <path fillRule="evenodd" d="M10 9a3 3 0 100-6 3 3 0 000 6zm-7 9a7 7 0 1114 0H3z" clipRule="evenodd"></path>
        </svg>
      </>
  );
});

export default UserIcon;