import React from "react";
import { cva, VariantProps } from "class-variance-authority";

const iconStyles = cva(
  'text-gray-800', 
  {
      variants: {
      },
      defaultVariants: {
      }
  }
);

export interface IconProps extends React.SVGAttributes<SVGElement>, VariantProps<typeof iconStyles> { 
}

export const VisibilityIcon = React.forwardRef<SVGSVGElement, IconProps>(({
  className,
  ...props
} : IconProps, ref) => {
  return (
      <>
        <svg ref={ref} className={iconStyles({className})} aria-hidden="true" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 20 14" {...props}>
          <g stroke="currentColor" strokeLinecap="round" strokeLinejoin="round" strokeWidth="2">
            <path d="M10 10a3 3 0 1 0 0-6 3 3 0 0 0 0 6Z"/>
            <path d="M10 13c4.97 0 9-2.686 9-6s-4.03-6-9-6-9 2.686-9 6 4.03 6 9 6Z"/>
          </g>
        </svg>
      </>
  );
});

export default VisibilityIcon;