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

export const TextIcon = React.forwardRef<SVGSVGElement, IconProps>(({
  className,
  ...props
} : IconProps, ref) => {
  return (
      <>
        <svg ref={ref} className={iconStyles({className})} aria-hidden="true" xmlns="http://www.w3.org/2000/svg" fill="currentColor" viewBox="0 0 14 14" {...props}>
          <path stroke="currentColor" strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M3 1h8M1 5h12M3 9h8M1 13h12"/>
        </svg>
      </>
  );
});

export default TextIcon;