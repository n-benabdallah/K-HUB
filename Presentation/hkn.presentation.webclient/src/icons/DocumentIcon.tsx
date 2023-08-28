import React from "react";
import { cva, VariantProps } from "class-variance-authority";

const iconStyles = cva(
  'text-gray-800 dark:text-white', 
  {
      variants: {
      },
      defaultVariants: {
      }
  }
);

export interface IconProps extends React.SVGAttributes<SVGElement>, VariantProps<typeof iconStyles> { 
}

export const DocumentIcon = React.forwardRef<SVGSVGElement, IconProps>(({
  className,
  ...props
} : IconProps, ref) => {
  return (
      <>
        <svg ref={ref} className={iconStyles({className})} aria-hidden="true" xmlns="http://www.w3.org/2000/svg" fill="currentColor" viewBox="0 0 20 20" {...props}>
          <path d="M5 5V.13a2.96 2.96 0 0 0-1.293.749L.879 3.707A2.98 2.98 0 0 0 .13 5H5Z"/>
          <path d="M14.066 0H7v5a2 2 0 0 1-2 2H0v11a1.97 1.97 0 0 0 1.934 2h12.132A1.97 1.97 0 0 0 16 18V2a1.97 1.97 0 0 0-1.934-2Z"/>
        </svg>
      </>
  );
});

export default DocumentIcon;